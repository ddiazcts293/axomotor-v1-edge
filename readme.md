# AxoMotor Edge Module

Este es el repositorio para el modulo Edge Computing del proyecto AxoMotor.

## Descripción

AxoMotor es un sistema de monitoreo vehicular que protege el automóvil de robos e intrusiones y registra lo que ocurre en un percance vial. Se compone de un módulo instalado en el vehículo, un servidor en la nube, una plataforma web para consultar la información y una aplicación móvil que recibe las alertas.

## Instalación

**Componentes requieridos:**

- dotnet 10.0
- dotnet-ef
- Docker Compose

**Pasos:**

1. Clonar este repositorio `git clone https://github.com/ddiazcts293/axomotor-v1-edge.git`.
2. Establecer configuración de entorno en `src/AxoMotor.Edge/appsettings.json`.
2. Levantar contendores con Docker `docker compose up -d`.
3. Aplicar migraciones con `dotnet ef database update`.
4. Iniciar servidor API rest con `dotnet run`.

La plataforma es accesible a través del localhost en el puerto 8001.

**URLs:**

- Swagger: `http://localhost:8001/swagger/index.html`
- Adminer: `http://localhost:8081/`

## Contribuir

Para realizar cambios en este repositorio es necesario crear un fork y una nueva rama especificando la contribución que se está realizando. Usar nombres cortos y descriptivos, de preferencia en minúsculas.

**Lineamientos**:
- El código del proyecto debe estar escrito en inglés, pero los comentarios si pueden estar en español.
- Usar la convención PascalUpperCase para nombrar archivos, clases, funciones y propiedades.
- Usar la convención camelCase para nombrar variables.

## Documentación

TODO
