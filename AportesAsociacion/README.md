# \# AportesAsociacion — Estructura de Datos (C#)

# 

# Aplicación de consola en \*\*C#\*\* (.NET) para gestionar el registro y consulta de aportes mensuales de una asociación de empleados, desarrollada como práctica de la \*\*Guía de Prácticas #01\*\* (Unidad I — \*Estructura de Datos\*, UEA-L-UFB-032).

# Trabajado por Atiencia Vasquez Jamie Naomi y Octavio Manuel Álvarez Cedeño .

# 

# \## Características principales

# 

# \- \*\*Estructuras sin colecciones genéricas:\*\* utiliza vectores (`Empleado\[]`, `string\[]`), matrices bidimensionales (`decimal\[,]`, `RegistroAporte\[,]`, tamaño `\[30, 12]`) y el `struct` `RegistroAporte`.

# \- \*\*POO y encapsulamiento:\*\* clases `Empleado` y `GestorAsociacion` con atributos privados y validación en propiedades.

# \- \*\*Tipos de datos y conversiones:\*\* `int`, `decimal`, `char`, `string` y `bool`, con `int.Parse`, `decimal.TryParse` y conversión explícita `(double)` para promedios.

# \- \*\*Control de errores:\*\* validaciones de cédula (10 dígitos), mes (1–12), montos positivos, estados (`A`/`P`) y bloques `try/catch` sin cerrar el programa ante meses duplicados.

# \- \*\*Precarga inicial:\*\* incluye 3 empleados de ejemplo con aportes de enero a marzo.

# 

# \## Mapa de etiquetas para la defensa en video

# 

# El código en `Program.cs` incluye etiquetas `// \[DEMOSTRAR - ...]` para ubicar rápidamente cada requisito durante la demostración:

# 

# | Etiqueta | Qué demostrar en el video |

# | :--- | :--- |

# | `REQUISITO 1` | `struct RegistroAporte`, vectores `Empleado\[]` / `string\[]` y matrices `\[30, 12]`. |

# | `REQUISITO 2` | Clases encapsuladas `Empleado`, `GestorAsociacion` y menú en `Program`. |

# | `REQUISITO 3` | Tipos primitivos y conversiones (`int.Parse`, `decimal.TryParse`, `(double)`). |

# | `REQUISITO 4` | Validaciones y excepciones (cédula inválida, mes fuera de rango, monto no numérico, mes duplicado). |

# | `REQUISITO 5` | Menú completo: registrar, visualizar, consultar por criterio, reporte de resumen y salir. |

# 

# \## Ejecución

# 

# Desde la carpeta `AportesAsociacion`:

# 

# ```bash

# dotnet run

