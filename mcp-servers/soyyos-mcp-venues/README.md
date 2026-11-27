# `soyyos-mcp-venues` — Servidor MCP Oficial de Recintos y Eventos

> **Licencia:** MIT (parte del repositorio comunitario `croketworld/SoyyoS`)  
> **Protocolo:** Model Context Protocol (MCP) · **Autenticación:** OAuth2 (`auth.croket.tech`) con scopes mínimos de solo lectura.

## Herramientas MCP expuestas
1. `list_venue_events`: Consulta eventos y festivales públicos activos en `sys-venues` (ciudad, fechas, soporte multicámara *"Momentos Temazo"*).
2. `get_venue_schedule`: Devuelve horarios, escenarios y puntos de interés públicos de un evento.
3. `list_discover_creators`: Consulta creadores verificados (artistas, músicos, diseñadores SFX y desarrolladores indie) filtrados por categoría.

## Privacidad por Diseño
- Nunca expone PII, ubicaciones de usuarios, datos de menores (`sys-guardian`) ni claves de bóveda (`sys-vault`).
- Todas las llamadas con contexto de usuario requieren consentimiento explícito y token OAuth2 de corta duración.
