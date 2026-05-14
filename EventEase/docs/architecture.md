# Architecture Overview

EventEase is a Blazor WebAssembly single-page application. It uses in-memory services to demonstrate patterns:

- SessionService: a lightweight in-memory token store for demo session handling.
- AttendanceService: thread-safe in-memory tracker for event attendance.
- LocalStorageHelper: JSInterop wrapper for simple localStorage usage in the browser.

For production, move services to server-side APIs and add persistent storage.
