namespace CorpWiki.Infrastructure.MockData.Seed;

internal static class SeedData
{
    public static readonly string[] CategoryDefinitions =
    {
        "Desarrollo .NET y C#", "Arquitectura de Software", "DevOps y CI/CD",
        "Infraestructura", "Seguridad de Aplicaciones", "Core Bancario",
        "Bases de Datos", "APIs y Microservicios", "Frontend Blazor",
        "Soporte Técnico", "Certificación y QA", "Redes y Conectividad"
    };

    public static readonly string[] CategoryIcons =
    {
        "code-2", "layout-template", "infinity",
        "server", "shield-check", "database",
        "database", "file-json", "monitor",
        "headset", "check-circle", "network"
    };

    // Colores corporativos: rojo, burdeos, grises oscuros, azules noche
    public static readonly string[] CategoryColors =
    {
        "#C41230", "#8B0E25", "#1A4A2E",
        "#1A2E4A", "#5C1A2D", "#8B0E25",
        "#1A3A4A", "#2D3A5C", "#4A2D1A",
        "#3A3A3A", "#2D4A3A", "#1A3040"
    };

    public static readonly string[] TagWords =
    {
        ".NET 8", "C#", "Blazor Server", "ASP.NET Core", "Entity Framework",
        "SQL Server", "Oracle", "Clean Architecture", "DDD", "CQRS",
        "MediatR", "JWT", "OAuth2", "Identity Server", "SignalR",
        "Docker", "Kubernetes", "Azure DevOps", "Git", "Gitea",
        "CI/CD", "IIS", "Windows Server 2022", "Linux Red Hat", "Active Directory",
        "MFA", "RPGLE", "RPG AS400", "Core Bancario", "Transacciones",
        "Middleware", "Batch", "Sincronización", "Microservicios", "REST API",
        "Minimal API", "gRPC", "Swagger OpenAPI", "Postman", "Deploy",
        "Certificación UAT", "QA", "Smoke Test", "Producción", "Incidente",
        "Troubleshooting", "DNS", "VPN", "Firewall", "Balanceador de carga",
        "Certificados SSL", "Hardening", "Auditoría", "Roles y Permisos",
        "Azure Key Vault", "Application Insights", "Logging Serilog", "Health Checks",
        "Background Services", "Hosted Services", "Workers", "Message Queue",
        "RabbitMQ", "Branching Strategy", "Pull Request", "Code Review",
        "Pipeline YAML", "Artefactos", "Versionamiento Semántico", "Rollback",
        "Backup SQL", "Restore", "Replicación", "Alta Disponibilidad",
        "Load Balancing", "Proxy Reverso", "NGINX", "Let's Encrypt",
        "Audit Log", "GDPR Bancario", "Cifrado AES", "Hashing SHA256",
        "Penetration Testing", "OWASP", "XSS", "SQL Injection", "CORS"
    };

    public static readonly (string Name, string Role, string Department)[] Authors =
    {
        ("Hiavert Maldonado",   "Señor Fiesta",        "Arquitectura de Software"),
        ("Mario Aceituno",       "Tech Lead .NET",              "Desarrollo Core Bancario"),
        ("Aderly Moncada",  "Especialista DevOps",         "DevOps e Infraestructura"),
        ("Valerina Capuchina",   "Analista de Seguridad TI",    "Seguridad"),
        ("Hiavert Ucles",    "DBA Jr",                  "Bases de Datos"),
        ("Rafael Gonzalez ostia tio",  "Desarrollador Blazor",        "Desarrollo Frontend")
        
    };

    public static readonly string[] ArticleTopicPool =
    {
        // .NET / C#
        "Guía de configuración de JWT en ASP.NET Core 8",
        "Implementación de Clean Architecture en proyectos bancarios",
        "Manejo de excepciones global en APIs .NET",
        "Configuración de Health Checks en microservicios",
        "Implementación de CQRS con MediatR en .NET 8",
        "Background Services y Workers en ASP.NET Core",
        "Integración de Serilog para logging estructurado",
        "Entity Framework Core: migraciones en ambiente controlado",
        "Implementación de audit log en aplicaciones financieras",
        "Configuración de Azure Key Vault desde .NET",
        // Blazor
        "Blazor Server: comunicación en tiempo real con SignalR",
        "Gestión de estado en Blazor con servicios Scoped",
        "Componentes reutilizables en Blazor para sistemas bancarios",
        "Autenticación con Identity en Blazor Server",
        "Renderizado interactivo en Blazor .NET 8",
        // Core Bancario
        "Integración con Core Bancario mediante REST API interna",
        "Procedimiento de sincronización batch nocturna",
        "Consumo de servicios RPGLE desde .NET",
        "Gestión de transacciones distribuidas en el Core",
        "Mapeo de códigos de error del Core Bancario",
        // DevOps
        "Pipeline CI/CD con Azure DevOps para proyectos .NET",
        "Git Flow estándar para equipos del banco",
        "Proceso de Pull Request y revisión de código",
        "Configuración de artefactos y versionamiento en DevOps",
        "Automatización de pruebas en pipeline de integración",
        // Infraestructura
        "Despliegue en IIS 10 con Windows Server 2022",
        "Configuración de Docker para ambiente de desarrollo",
        "Kubernetes: despliegue de microservicios en el clúster interno",
        "Gestión de certificados SSL en IIS",
        "Configuración de proxy reverso con NGINX",
        // Seguridad
        "Implementación de MFA para aplicaciones internas",
        "Hardening de servidores Windows en ambiente bancario",
        "Políticas de contraseñas con Active Directory",
        "Configuración de CORS en APIs del banco",
        "Prevención de SQL Injection en consultas dinámicas",
        // Bases de Datos
        "Optimización de consultas en SQL Server",
        "Procedimiento de backup y restauración SQL Server",
        "Replicación de bases de datos para alta disponibilidad",
        "Migración de Oracle a SQL Server: guía práctica",
        "Índices y estadísticas: mantenimiento mensual",
        // Certificación y QA
        "Checklist de liberación a producción",
        "Procedimiento de smoke testing post-deploy",
        "Proceso de certificación en ambiente UAT",
        "Registro de evidencias para auditoría de releases",
        "Validaciones obligatorias antes de pasar a producción",
        // Soporte
        "Resolución de errores 500 en IIS: guía rápida",
        "Troubleshooting de conectividad con el Core Bancario",
        "Procedimiento para incidentes críticos en producción",
        "Errores frecuentes en despliegues y cómo resolverlos",
        "Guía de soporte nivel 2 para aplicaciones .NET",
        // Redes
        "Configuración de VPN site-to-site",
        "Gestión de DNS interno del banco",
        "Configuración de balanceador F5 para APIs",
        "Políticas de firewall para servicios bancarios",
        "Monitoreo de red con herramientas internas"
    };

    public static readonly string[] ArticleTopicTemplates =
    {
        "{0}", "Manual técnico: {0}", "Procedimiento: {0}",
        "Guía de {0}", "Mejores prácticas: {0}", "Referencia rápida: {0}",
        "Checklist de {0}", "Troubleshooting: {0}", "Estándar interno: {0}",
        "Actualización: {0}"
    };

    public static readonly string[] NewsTemplates =
    {
        "Publicada nueva versión del manual de {0}",
        "Actualización del procedimiento de {0}",
        "Aviso: cambios en la configuración de {0}",
        "Nuevo estándar aprobado para {0}",
        "Recordatorio: revisión anual de {0}",
        "Incidente resuelto relacionado con {0}",
        "Mejora disponible en el proceso de {0}"
    };

    public static readonly string[] MediaBaseNames =
    {
        "diagrama-arquitectura", "manual-despliegue", "checklist-certificacion",
        "procedimiento-incidente", "esquema-base-datos", "flujo-transacciones",
        "guia-configuracion", "politica-seguridad", "estandar-desarrollo",
        "plantilla-evidencias", "mapa-integraciones", "diagrama-red",
        "presentacion-sprint", "acta-release", "registro-cambios",
        "especificacion-api", "modelo-datos", "plan-rollback",
        "reporte-vulnerabilidades", "documento-arquitectura"
    };
}
