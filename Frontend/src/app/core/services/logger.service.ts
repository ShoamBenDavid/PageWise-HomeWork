import { Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';

/**
 * Log Level Enum
 */
export enum LogLevel {
  DEBUG = 0,
  INFO = 1,
  WARN = 2,
  ERROR = 3
}

/**
 * Logger Service for centralized logging
 * Implements structured logging with different log levels
 */
@Injectable({
  providedIn: 'root'
})
export class LoggerService {
  private readonly isProduction = environment.production;
  private readonly minLogLevel = this.isProduction ? LogLevel.WARN : LogLevel.DEBUG;

  /**
   * Debug level logging
   */
  debug(message: string, data?: unknown): void {
    this.writeLog(LogLevel.DEBUG, message, data);
  }

  /**
   * Info level logging (alias: log)
   */
  log(message: string, data?: unknown): void {
    this.writeLog(LogLevel.INFO, message, data);
  }

  /**
   * Warning level logging
   */
  warn(message: string, data?: unknown): void {
    this.writeLog(LogLevel.WARN, message, data);
  }

  /**
   * Error level logging
   */
  error(message: string, data?: unknown): void {
    this.writeLog(LogLevel.ERROR, message, data);
  }

  /**
   * Write log entry with timestamp and structured data
   */
  private writeLog(level: LogLevel, message: string, data?: unknown): void {
    if (level < this.minLogLevel) {
      return;
    }

    const timestamp = new Date().toISOString();
    const levelName = LogLevel[level];
    const logEntry = {
      timestamp,
      level: levelName,
      message,
      ...(data !== undefined && { data })
    };

    switch (level) {
      case LogLevel.DEBUG:
        console.debug(`[${timestamp}] [DEBUG]`, message, data ?? '');
        break;
      case LogLevel.INFO:
        console.info(`[${timestamp}] [INFO]`, message, data ?? '');
        break;
      case LogLevel.WARN:
        console.warn(`[${timestamp}] [WARN]`, message, data ?? '');
        break;
      case LogLevel.ERROR:
        console.error(`[${timestamp}] [ERROR]`, message, data ?? '');
        break;
    }

    // In production, you could send logs to a remote service
    if (this.isProduction && level >= LogLevel.ERROR) {
      this.sendToRemoteLogging(logEntry);
    }
  }

  /**
   * Send logs to remote logging service (placeholder)
   */
  private sendToRemoteLogging(logEntry: unknown): void {
    // Implement remote logging integration here
    // Example: Send to Application Insights, LogRocket, etc.
    // For now, this is a placeholder
    
    // fetch('/api/logs', {
    //   method: 'POST',
    //   headers: { 'Content-Type': 'application/json' },
    //   body: JSON.stringify(logEntry)
    // }).catch(() => {});
  }
}

