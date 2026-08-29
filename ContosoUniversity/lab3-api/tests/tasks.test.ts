import { Task } from "../src/models/task.js";
import { api, createTestTask, validTaskInput } from "./setup.js";

describe("Task API", () => {
  describe("GET /tasks", () => {
    it("returns an empty task collection", async () => {
      const response = await api.get("/tasks");

      expect(response.status).toBe(200);
      expect(response.body).toEqual([]);
    });

    it("returns all created tasks", async () => {
      await createTestTask({ title: "First task" });
      await createTestTask({ title: "Second task" });

      const response = await api.get("/tasks");

      expect(response.status).toBe(200);
      expect(response.body).toHaveLength(2);
      expect(response.body.map((task: Task) => task.title)).toEqual([
        "First task",
        "Second task",
      ]);
    });
  });

  describe("POST /tasks", () => {
    it("creates a task and applies generated fields", async () => {
      const response = await createTestTask();

      expect(response.status).toBe(201);
      expect(response.body).toMatchObject(validTaskInput);
      expect(response.body.id).toEqual(expect.any(String));
      expect(response.body.createdAt).toEqual(expect.any(String));
      expect(response.body.updatedAt).toBe(response.body.createdAt);
    });

    it("applies defaults for optional fields", async () => {
      const response = await api.post("/tasks").send({ title: "Minimal task" });

      expect(response.status).toBe(201);
      expect(response.body).toMatchObject({
        title: "Minimal task",
        description: "",
        status: "todo",
      });
    });

    it("rejects a missing title", async () => {
      const response = await api.post("/tasks").send({ description: "No title" });

      expect(response.status).toBe(400);
      expect(response.body.error.code).toBe("VALIDATION_ERROR");
      expect(response.body.error.details).toContainEqual(
        expect.objectContaining({ path: "title" }),
      );
    });

    it("rejects an invalid title type", async () => {
      const response = await api.post("/tasks").send({ title: 42 });

      expect(response.status).toBe(400);
      expect(response.body.error.code).toBe("VALIDATION_ERROR");
    });

    it("rejects an empty or whitespace-only title", async () => {
      const response = await api.post("/tasks").send({ title: "   " });

      expect(response.status).toBe(400);
      expect(response.body.error.details).toContainEqual({
        path: "title",
        message: "Title is required",
      });
    });

    it("accepts a description at the maximum length", async () => {
      const description = "a".repeat(2000);
      const response = await createTestTask({ description });

      expect(response.status).toBe(201);
      expect(response.body.description).toHaveLength(2000);
    });

    it("rejects a description over the maximum length", async () => {
      const response = await createTestTask({ description: "a".repeat(2001) });

      expect(response.status).toBe(400);
      expect(response.body.error.code).toBe("VALIDATION_ERROR");
      expect(response.body.error.details).toContainEqual(
        expect.objectContaining({ path: "description" }),
      );
    });
  });

  describe("GET /tasks/:id", () => {
    it("returns an existing task", async () => {
      const created = await createTestTask();

      const response = await api.get(`/tasks/${created.body.id}`);

      expect(response.status).toBe(200);
      expect(response.body).toEqual(created.body);
    });

    it("returns 404 for a non-existent task", async () => {
      const response = await api.get("/tasks/non-existent-id");

      expect(response.status).toBe(404);
      expect(response.body.error).toMatchObject({
        code: "TASK_NOT_FOUND",
        message: "Task was not found",
      });
    });
  });

  describe("PUT /tasks/:id", () => {
    it("replaces the editable fields of an existing task", async () => {
      const created = await createTestTask();
      const update = {
        title: "Updated task",
        description: "Updated description",
        status: "done",
      };

      const response = await api.put(`/tasks/${created.body.id}`).send(update);

      expect(response.status).toBe(200);
      expect(response.body).toMatchObject(update);
      expect(response.body.id).toBe(created.body.id);
      expect(response.body.createdAt).toBe(created.body.createdAt);
      expect(new Date(response.body.updatedAt).getTime()).toBeGreaterThanOrEqual(
        new Date(created.body.updatedAt).getTime(),
      );
    });

    it("rejects missing required update fields", async () => {
      const created = await createTestTask();

      const response = await api
        .put(`/tasks/${created.body.id}`)
        .send({ title: "Incomplete update" });

      expect(response.status).toBe(400);
      expect(response.body.error.code).toBe("VALIDATION_ERROR");
    });

    it("rejects an invalid status type", async () => {
      const created = await createTestTask();

      const response = await api.put(`/tasks/${created.body.id}`).send({
        title: "Invalid update",
        description: "Invalid status type",
        status: 1,
      });

      expect(response.status).toBe(400);
      expect(response.body.error.details).toContainEqual(
        expect.objectContaining({ path: "status" }),
      );
    });

    it("returns 404 for a non-existent task", async () => {
      const response = await api.put("/tasks/non-existent-id").send({
        title: "Updated task",
        description: "Updated description",
        status: "in-progress",
      });

      expect(response.status).toBe(404);
      expect(response.body.error.code).toBe("TASK_NOT_FOUND");
    });
  });

  describe("DELETE /tasks/:id", () => {
    it("deletes an existing task", async () => {
      const created = await createTestTask();

      const response = await api.delete(`/tasks/${created.body.id}`);

      expect(response.status).toBe(204);
      expect(response.text).toBe("");
      expect((await api.get(`/tasks/${created.body.id}`)).status).toBe(404);
    });

    it("returns 404 for a non-existent task", async () => {
      const response = await api.delete("/tasks/non-existent-id");

      expect(response.status).toBe(404);
      expect(response.body.error.code).toBe("TASK_NOT_FOUND");
    });
  });
});