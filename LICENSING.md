# Política de Licenciamiento Mixto — `croketworld/SoyyoS`

Este repositorio utiliza un modelo de **licencia mixta Open Source**:

1. **Licencia por defecto (MIT):** Todo archivo, documentación, plantilla, SDK o conector que no indique explícitamente otra licencia en su subcarpeta se distribuye bajo la licencia **MIT** (ver `LICENSE` en la raíz).
2. **Licencias específicas por plugin, integración o servidor MCP:**
   - Cualquier subdirectorio bajo `plugins/`, `integrations/`, `mcp-servers/` o `addons/` puede incluir su propio archivo `LICENSE` (por ejemplo, **Apache-2.0**, **BSD-3-Clause** u otra licencia OSI aprobada compatible con las dependencias del software de terceros integrado).
   - Cada módulo debe declarar su identificador SPDX en su `README.md` y metadatos (`LicenseSpdx`).
3. **Aislamiento del núcleo privado:** Ningún componente con licencia copyleft incompatible se enlaza en el repositorio privado `croketworld/SoYYoS_App`; toda integración ocurre exclusivamente mediante contratos públicos (REST, gRPC, Webhooks o MCP).
