import request, { Response } from "supertest";

import { app } from "../src/app.js";
import { CreateTaskInput, Task } from "../src/models/task.js";

export const api = request(app);

export const validTaskInput: CreateTaskInput = {
  title: "Write API tests",
  description: "Cover the task API with Jest and Supertest",
  status: "todo",
};

/**
 * Creates a task through the public HTTP API.
 *
 * @param overrides - Properties that replace the default valid task input.
 * @returns The Supertest response containing the created task.
 *
 * @example
 * const response = await createTestTask({ status: "done" });
 */
export async function createTestTask(
  overrides: Partial<CreateTaskInput> = {},
): Promise<Response> {
  return api.post("/tasks").send({ ...validTaskInput, ...overrides });
}

/**
 * Removes every task through the public HTTP API.
 *
 * @returns A promise that resolves after all tasks have been removed.
 *
 * @example
 * await clearTasks();
 */
export async function clearTasks(): Promise<void> {
  const response = await api.get("/tasks");
  const tasks = response.body as Task[];

  for (const task of tasks) {
    await api.delete(`/tasks/${task.id}`);
  }
}

beforeEach(async () => {
  await clearTasks();
});