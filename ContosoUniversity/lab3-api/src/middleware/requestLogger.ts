import { RequestHandler } from "express";

/**
 * Logs request and response metadata after each response finishes.
 *
 * @example
 * app.use(requestLogger);
 *
 * @returns Express middleware that logs the timestamp, method, URL, status code,
 * and response time.
 */
export const requestLogger: RequestHandler = (request, response, next) => {
  const timestamp = new Date().toISOString();
  const startTime = process.hrtime.bigint();

  response.on("finish", () => {
    const elapsedNanoseconds = process.hrtime.bigint() - startTime;
    const responseTimeMilliseconds = Number(elapsedNanoseconds) / 1_000_000;

    console.log(
      `${timestamp} ${request.method} ${request.originalUrl} ${response.statusCode} ${responseTimeMilliseconds.toFixed(2)} ms`,
    );
  });

  next();
};