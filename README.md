# PlayniteWebsocket

A lightweight WebSocket-based event bridge for Playnite, designed to expose game lifecycle events and allow external applications to react in real time.

This project provides a simple event pipeline from Playnite → WebSocket → external clients.

This project is currently in early development / proof-of-concept stage.

---

## Project Structure

### PlayniteWebsocket.Plugin
The Playnite extension that runs inside the Playnite application.
- Relays Playnite events to a websocket
- Accepts requests to control API

---

### PlayniteWebsocket.Core
Shared protocol and event definitions used across the system.

---

### PlayniteWebsocket.Client
A client-side SDK for connecting to the Playnite WebSocket server.


