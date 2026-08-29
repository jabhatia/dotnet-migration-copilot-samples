import { randomUUID } from "node:crypto";

import { CreateTaskInput, Task, UpdateTaskInput } from "../models/task.js";

const tasks: Task[] = [];

export function getTasks(): Task[] {
  return tasks;
}

export function getTaskById(id: string): Task | undefined {
  return tasks.find((task) => task.id === id);
}

export function createTask(input: CreateTaskInput): Task {
  const now = new Date().toISOString();
  const task: Task = {
    id: randomUUID(),
    title: input.title,
    description: input.description ?? "",
    status: input.status ?? "todo",
    createdAt: now,
    updatedAt: now,
  };

  tasks.push(task);
  return task;
}

export function updateTask(id: string, input: UpdateTaskInput): Task | undefined {
  const task = getTaskById(id);

  if (!task) {
    return undefined;
  }

  task.title = input.title;
  task.description = input.description;
  task.status = input.status;
  task.updatedAt = new Date().toISOString();

  return task;
}

export function deleteTask(id: string): boolean {
  const taskIndex = tasks.findIndex((task) => task.id === id);

  if (taskIndex === -1) {
    return false;
  }

  tasks.splice(taskIndex, 1);
  return true;
}