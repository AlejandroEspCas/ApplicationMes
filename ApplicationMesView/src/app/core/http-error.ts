import { HttpErrorResponse } from '@angular/common/http';

interface ProblemDetails {
  title?: string;
  detail?: string;
  errors?: Record<string, string[]>;
}

export function extractErrorMessage(error: unknown): string {
  if (error instanceof HttpErrorResponse) {
    const body = error.error;

    if (typeof body === 'string' && body.trim().length > 0) {
      return body;
    }

    if (body && typeof body === 'object') {
      const problem = body as ProblemDetails;

      if (problem.errors) {
        const messages = Object.values(problem.errors)
          .flat()
          .filter((message): message is string => typeof message === 'string' && message.trim().length > 0);

        if (messages.length > 0) {
          return messages.join(' ');
        }
      }

      if (typeof problem.detail === 'string' && problem.detail.trim().length > 0) {
        return problem.detail;
      }

      if (typeof problem.title === 'string' && problem.title.trim().length > 0) {
        return problem.title;
      }
    }

    if (error.message) {
      return error.message;
    }
  }

  if (error instanceof Error && error.message) {
    return error.message;
  }

  return 'An unexpected error occurred.';
}
