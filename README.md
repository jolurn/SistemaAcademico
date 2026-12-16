# 🎓 Sistema Académico API - .NET 10 & Clean Architecture

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET%2010-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![EF Core](https://img.shields.io/badge/EF%20Core-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?style=for-the-badge&logo=microsoft-sql-server&logoColor=white)
![AWS Elastic Beanstalk](https://img.shields.io/badge/AWS%20Elastic%20Beanstalk-FF9900?style=for-the-badge&logo=amazon-aws&logoColor=white)
![xUnit](https://img.shields.io/badge/xUnit-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)

Sistema backend desarrollado en **C# y .NET 10** para la gestión académica. Implementa **Clean Architecture (Arquitectura Limpia)** dividida en capas, aplicando los **5 Principios SOLID**, **Patrón Repositorio**, **Inyección de Dependencias** con distintos ciclos de vida, autenticación **JWT + BCrypt**, **13 pruebas unitarias** con **xUnit + Moq**, documentación con **Swagger** y **Docfx**, y despliegue en **AWS Elastic Beanstalk**.

## 🏗️ Estructura Física (Haz clic en los nombres para ver el código)

La solución `SistemaAcademico` está organizada bajo **Clean Architecture** en tres capas principales más su proyecto de pruebas unitarias:

- 📁 **Core (El Dominio):**
  - [Entidad Matricula](https://github.com/jolurn/SistemaAcademico/blob/master/Academico.Core/Models/Matricula.cs)
  - [Interfaz IMatriculaRepository](https://github.com/jolurn/SistemaAcademico/blob/master/Academico.Core/Interfaces/IMatriculaRepository.cs)
  - [Interfaz IMatriculaService](https://github.com/jolurn/SistemaAcademico/blob/master/Academico.Core/Interfaces/IMatriculaService.cs)
- 📁 **Infrastructure (Datos y Servicios):**
  - [AcademicoDbContext (EF Core)](https://github.com/jolurn/SistemaAcademico/blob/master/Academico.Infrastructure/Data/AcademicoDbContext.cs)
  - [MatriculaRepository](https://github.com/jolurn/SistemaAcademico/blob/master/Academico.Infrastructure/Repositories/MatriculaRepository.cs)
  - [MatriculaService](https://github.com/jolurn/SistemaAcademico/blob/master/Academico.Infrastructure/Services/MatriculaService.cs)
  - [MatriculaValidadorService](https://github.com/jolurn/SistemaAcademico/blob/master/Academico.Infrastructure/Services/MatriculaValidadorService.cs)
  - [InfoSistemaService](https://github.com/jolurn/SistemaAcademico/blob/master/Academico.Infrastructure/Services/InfoSistemaService.cs)
- 📁 **API (Presentación):**
  - [MatriculasController (Protegido por Roles)](https://github.com/jolurn/SistemaAcademico/blob/master/Academico.API/Controllers/MatriculasController.cs)
  - [Program.cs (DI, JWT y Swagger)](https://github.com/jolurn/SistemaAcademico/blob/master/Academico.API/Program.cs)
- 🧪 **Tests (Pruebas Unitarias):**
  - [MatriculaValidadorServiceTests.cs](https://github.com/jolurn/SistemaAcademico/blob/master/Academico.Tests/MatriculaValidadorServiceTests.cs)
  - [MatriculaRepositoryMockTests.cs](https://github.com/jolurn/SistemaAcademico/blob/master/Academico.Tests/MatriculaRepositoryMockTests.cs)

## 🛠️ Principios SOLID y Patrones Aplicados

- **S - Single Responsibility (SRP):** El [MatriculasController](https://github.com/jolurn/SistemaAcademico/blob/master/Academico.API/Controllers/MatriculasController.cs) gestiona las peticiones HTTP y respuestas, `MatriculaValidadorService` valida las reglas de solicitud de matrícula, y `MatriculaService` coordina el flujo de negocio.
- **O - Open/Closed (OCP):** El sistema permite extender reglas, validaciones o servicios mediante nuevas implementaciones e interfaces sin alterar el código ya probado.
- **L - Liskov Substitution (LSP):** Cualquier implementación de [IMatriculaRepository](https://github.com/jolurn/SistemaAcademico/blob/master/Academico.Core/Interfaces/IMatriculaRepository.cs) o [IMatriculaService](https://github.com/jolurn/SistemaAcademico/blob/master/Academico.Core/Interfaces/IMatriculaService.cs) puede sustituirse sin romper el comportamiento esperado.
- **I - Interface Segregation (ISP):** Las interfaces están definidas según la responsabilidad del dominio (`IMatriculaRepository`, `IMatriculaService`) evitando contratos innecesarios o acoplados a la capa web.
- **D - Dependency Inversion (DIP):** Las capas superiores y servicios dependen de abstracciones y se registran en [Program.cs](https://github.com/jolurn/SistemaAcademico/blob/master/Academico.API/Program.cs) con sus ciclos de vida:
  - `Singleton`: `InfoSistemaService`
  - `Transient`: `MatriculaValidadorService`
  - `Scoped`: `IMatriculaRepository`, `IMatriculaService` y `AuthService`

## 🧪 Pruebas Unitarias (xUnit + Moq)

El proyecto cuenta con **13 pruebas unitarias automatizadas** (superadas al 100%) siguiendo el patrón *Arrange - Act - Assert* sin depender de la base de datos real:
- [MatriculaValidadorServiceTests.cs](https://github.com/jolurn/SistemaAcademico/blob/master/Academico.Tests/MatriculaValidadorServiceTests.cs) (9 pruebas de validación de solicitudes y casos límite)
- [MatriculaRepositoryMockTests.cs](https://github.com/jolurn/SistemaAcademico/blob/master/Academico.Tests/MatriculaRepositoryMockTests.cs) (4 pruebas con mocks sobre `IMatriculaRepository`)

## 📚 Documentación

- **Swagger:** Documentación interactiva de los endpoints con soporte para autenticación `Bearer` (JWT) y comentarios XML.
- **Docfx:** Documentación técnica generada a partir del código fuente y comentarios XML (`docfx.json`).

## 🚀 Características Adicionales

- **Seguridad JWT:** Autenticación basada en tokens con roles (`Admin`, `Docente`, `Alumno`).
- **Encriptación BCrypt:** Las contraseñas se almacenan hasheadas, nunca en texto plano.
- **DTOs y Validaciones:** Separación de DTOs de entrada/salida con *Data Annotations* manteniendo `Academico.Core` libre de dependencias de `Academico.API`.
- **Despliegue en la Nube:** Preparado para publicarse como paquete `.zip` (`Release`) en **AWS Elastic Beanstalk** conectado a SQL Server.

## ⚙️ Cómo ejecutar este proyecto localmente

1. Clona este repositorio y abre la solución (`SistemaAcademico.sln`) en Visual Studio:
   ```bash
   git clone [https://github.com/jolurn/SistemaAcademico.git](https://github.com/jolurn/SistemaAcademico.git)
   cd SistemaAcademico

2. Configura la cadena de conexión y los parámetros JWT mediante variables de entorno o User Secrets (sin subir secretos reales al repositorio):
   ```bash
   ConnectionStrings__DefaultConnection="Server=TU_SERVIDOR;Database=SistemaAcademico;User Id=TU_USUARIO;Password=TU_PASSWORD;TrustServerCertificate=True;"
Jwt__Key="TU_CLAVE_SECRETA_SEGURA"
Jwt__Issuer="SistemaAcademicoAPI"
Jwt__Audience="SistemaAcademicoClient"

3. Restaura, compila y ejecuta las pruebas unitarias:
   ```bash
   dotnet restore
   dotnet build
   dotnet test
   
4. Ejecuta la API y abre Swagger UI:
   ```bash
   dotnet run --project Academico.API/Academico.API.csproj
   
   Swagger: https://localhost:7256/swagger (o el puerto configurado en launchSettings.json)

Docfx (opcional): docfx docfx.json --serve en http://localhost:8080

## Publicación en AWS Elastic Beanstalk
```bash
  dotnet clean
  dotnet build -c Release
  dotnet test -c Release --no-build
  dotnet publish Academico.API/Academico.API.csproj -c Release -o ./publish
  Compress-Archive -Path ./publish/* -DestinationPath ./SistemaAcademico-publish.zip -Force
```
Sube SistemaAcademico-publish.zip a tu entorno de AWS Elastic Beanstalk y define las variables de entorno correspondientes (ConnectionStrings__DefaultConnection, Jwt__Key, Jwt__Issuer, Jwt__Audience).
Aquí tienes el `README.md` para `[https://github.com/jolurn/SistemaAcademico](https://github.com/jolurn/SistemaAcademico)`, adaptado con el estilo, badges, estructura y enlaces a tu repositorio de GitHub que usaste como guía.

*(Nota: En la sección **Estructura Física**, revisa si la rama por defecto en GitHub es `main` o `master` y ajusta un par de nombres de archivo si en tu repo tienen otro nombre, como `Matricula.cs` o `Program.cs`).*

```markdown
# 🎓 Sistema Académico API - .NET 10 & Clean Architecture

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET%2010-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![EF Core](https://img.shields.io/badge/EF%20Core-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?style=for-the-badge&logo=microsoft-sql-server&logoColor=white)
![AWS Elastic Beanstalk](https://img.shields.io/badge/AWS%20Elastic%20Beanstalk-FF9900?style=for-the-badge&logo=amazon-aws&logoColor=white)
![xUnit](https://img.shields.io/badge/xUnit-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)

Sistema backend desarrollado en **C# y .NET 10** para la gestión académica. Implementa **Clean Architecture (Arquitectura Limpia)** dividida en capas, aplicando los **5 Principios SOLID**, **Patrón Repositorio**, **Inyección de Dependencias** con distintos ciclos de vida, autenticación **JWT + BCrypt**, **13 pruebas unitarias** con **xUnit + Moq**, documentación con **Swagger** y **Docfx**, y despliegue en **AWS Elastic Beanstalk**.

## 🏗️ Estructura Física (Haz clic en los nombres para ver el código)

La solución `SistemaAcademico` está organizada bajo **Clean Architecture** en tres capas principales más su proyecto de pruebas unitarias:

- 📁 **Core (El Dominio):**
  - [Entidad Matricula](https://github.com/jolurn/SistemaAcademico/blob/master/Academico.Core/Models/Matricula.cs)
  - [Interfaz IMatriculaRepository](https://github.com/jolurn/SistemaAcademico/blob/master/Academico.Core/Interfaces/IMatriculaRepository.cs)
  - [Interfaz IMatriculaService](https://github.com/jolurn/SistemaAcademico/blob/master/Academico.Core/Interfaces/IMatriculaService.cs)
- 📁 **Infrastructure (Datos y Servicios):**
  - [AcademicoDbContext (EF Core)](https://github.com/jolurn/SistemaAcademico/blob/master/Academico.Infrastructure/Data/AcademicoDbContext.cs)
  - [MatriculaRepository](https://github.com/jolurn/SistemaAcademico/blob/master/Academico.Infrastructure/Repositories/MatriculaRepository.cs)
  - [MatriculaService](https://github.com/jolurn/SistemaAcademico/blob/master/Academico.Infrastructure/Services/MatriculaService.cs)
  - [MatriculaValidadorService](https://github.com/jolurn/SistemaAcademico/blob/master/Academico.Infrastructure/Services/MatriculaValidadorService.cs)
  - [InfoSistemaService](https://github.com/jolurn/SistemaAcademico/blob/master/Academico.Infrastructure/Services/InfoSistemaService.cs)
- 📁 **API (Presentación):**
  - [MatriculasController (Protegido por Roles)](https://github.com/jolurn/SistemaAcademico/blob/master/Academico.API/Controllers/MatriculasController.cs)
  - [Program.cs (DI, JWT y Swagger)](https://github.com/jolurn/SistemaAcademico/blob/master/Academico.API/Program.cs)
- 🧪 **Tests (Pruebas Unitarias):**
  - [MatriculaValidadorServiceTests.cs](https://github.com/jolurn/SistemaAcademico/blob/master/Academico.Tests/MatriculaValidadorServiceTests.cs)
  - [MatriculaRepositoryMockTests.cs](https://github.com/jolurn/SistemaAcademico/blob/master/Academico.Tests/MatriculaRepositoryMockTests.cs)

## 🛠️ Principios SOLID y Patrones Aplicados

- **S - Single Responsibility (SRP):** El [MatriculasController](https://github.com/jolurn/SistemaAcademico/blob/master/Academico.API/Controllers/MatriculasController.cs) gestiona las peticiones HTTP y respuestas, `MatriculaValidadorService` valida las reglas de solicitud de matrícula, y `MatriculaService` coordina el flujo de negocio.
- **O - Open/Closed (OCP):** El sistema permite extender reglas, validaciones o servicios mediante nuevas implementaciones e interfaces sin alterar el código ya probado.
- **L - Liskov Substitution (LSP):** Cualquier implementación de [IMatriculaRepository](https://github.com/jolurn/SistemaAcademico/blob/master/Academico.Core/Interfaces/IMatriculaRepository.cs) o [IMatriculaService](https://github.com/jolurn/SistemaAcademico/blob/master/Academico.Core/Interfaces/IMatriculaService.cs) puede sustituirse sin romper el comportamiento esperado.
- **I - Interface Segregation (ISP):** Las interfaces están definidas según la responsabilidad del dominio (`IMatriculaRepository`, `IMatriculaService`) evitando contratos innecesarios o acoplados a la capa web.
- **D - Dependency Inversion (DIP):** Las capas superiores y servicios dependen de abstracciones y se registran en [Program.cs](https://github.com/jolurn/SistemaAcademico/blob/master/Academico.API/Program.cs) con sus ciclos de vida:
  - `Singleton`: `InfoSistemaService`
  - `Transient`: `MatriculaValidadorService`
  - `Scoped`: `IMatriculaRepository`, `IMatriculaService` y `AuthService`

## 🧪 Pruebas Unitarias (xUnit + Moq)

El proyecto cuenta con **13 pruebas unitarias automatizadas** (superadas al 100%) siguiendo el patrón *Arrange - Act - Assert* sin depender de la base de datos real:
- [MatriculaValidadorServiceTests.cs](https://github.com/jolurn/SistemaAcademico/blob/master/Academico.Tests/MatriculaValidadorServiceTests.cs) (9 pruebas de validación de solicitudes y casos límite)
- [MatriculaRepositoryMockTests.cs](https://github.com/jolurn/SistemaAcademico/blob/master/Academico.Tests/MatriculaRepositoryMockTests.cs) (4 pruebas con mocks sobre `IMatriculaRepository`)

## 📚 Documentación

- **Swagger:** Documentación interactiva de los endpoints con soporte para autenticación `Bearer` (JWT) y comentarios XML.
- **Docfx:** Documentación técnica generada a partir del código fuente y comentarios XML (`docfx.json`).

## 🚀 Características Adicionales

- **Seguridad JWT:** Autenticación basada en tokens con roles (`Admin`, `Docente`, `Alumno`).
- **Encriptación BCrypt:** Las contraseñas se almacenan hasheadas, nunca en texto plano.
- **DTOs y Validaciones:** Separación de DTOs de entrada/salida con *Data Annotations* manteniendo `Academico.Core` libre de dependencias de `Academico.API`.
- **Despliegue en la Nube:** Preparado para publicarse como paquete `.zip` (`Release`) en **AWS Elastic Beanstalk** conectado a SQL Server.

## ⚙️ Cómo ejecutar este proyecto localmente

1. Clona este repositorio y abre la solución (`SistemaAcademico.sln`) en Visual Studio:
   ```bash
   git clone [https://github.com/jolurn/SistemaAcademico.git](https://github.com/jolurn/SistemaAcademico.git)
   cd SistemaAcademico

```

2. Configura la cadena de conexión y los parámetros JWT mediante variables de entorno o *User Secrets* (sin subir secretos reales al repositorio):
```bash
ConnectionStrings__DefaultConnection="Server=TU_SERVIDOR;Database=SistemaAcademico;User Id=TU_USUARIO;Password=TU_PASSWORD;TrustServerCertificate=True;"
Jwt__Key="TU_CLAVE_SECRETA_SEGURA"
Jwt__Issuer="SistemaAcademicoAPI"
Jwt__Audience="SistemaAcademicoClient"

```


3. Restaura, compila y ejecuta las pruebas unitarias:
```bash
dotnet restore
dotnet build
dotnet test

```


4. Ejecuta la API y abre **Swagger UI**:
```bash
dotnet run --project Academico.API/Academico.API.csproj

```


* Swagger: `https://localhost:7256/swagger` (o el puerto configurado en `launchSettings.json`)
* Docfx (opcional): `docfx docfx.json --serve` en `http://localhost:8080`



## ☁️ Publicación en AWS Elastic Beanstalk

```bash
dotnet clean
dotnet build -c Release
dotnet test -c Release --no-build
dotnet publish Academico.API/Academico.API.csproj -c Release -o ./publish
Compress-Archive -Path ./publish/* -DestinationPath ./SistemaAcademico-publish.zip -Force

```

Sube `SistemaAcademico-publish.zip` a tu entorno de **AWS Elastic Beanstalk** y define las variables de entorno correspondientes (`ConnectionStrings__DefaultConnection`, `Jwt__Key`, `Jwt__Issuer`, `Jwt__Audience`).

```

Si quieres, pégalo en la raíz del repo, haz `git add README.md`, `git commit -m "docs: add README.md"` y `git push`, y avísame si te falta algún detalle con el `.zip` o con AWS.

```
