import { Router } from "express";

import { ApiError } from "../middleware/errorHandler.js";
import {
  createTaskSchema,
  updateTaskSchema,
  validateBody,
} from "../middleware/validation.js";
import { CreateTaskInput, UpdateTaskInput } from "../models/task.js";
import {
  createTask,
  deleteTask,
  getTaskById,
  getTasks,
  updateTask,
} from "../storage/taskStore.js";

export const tasksRouter = Router();

tasksRouter.get("/", (_request, response) => {
  response.json(getTasks());
});

tasksRouter.get<{ id: string }>("/:id", (request, response, next) => {
  const task = getTaskById(request.params.id);

  if (!task) {
    next(new ApiError(404, "TASK_NOT_FOUND", "Task was not found"));
    return;
  }

  response.json(task);
});

tasksRouter.post("/", validateBody(createTaskSchema), (request, response) => {
  const task = createTask(request.body as CreateTaskInput);
  response.status(201).json(task);
});

tasksRouter.put<{ id: string }>("/:id", validateBody(updateTaskSchema), (request, response, next) => {
  const task = updateTask(request.params.id, request.body as UpdateTaskInput);

  if (!task) {
    next(new ApiError(404, "TASK_NOT_FOUND", "Task was not found"));
    return;
  }

  response.json(task);
});

tasksRouter.delete<{ id: string }>("/:id", (request, response, next) => {
  if (!deleteTask(request.params.id)) {
    next(new ApiError(404, "TASK_NOT_FOUND", "Task was not found"));
    return;
  }

  response.status(204).send();
});