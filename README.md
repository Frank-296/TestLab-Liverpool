# Prueba Técnica – Automatización de Pruebas Liverpool

Este repositorio contiene la implementación de casos de prueba automatizados como parte de la prueba técnica para **El Puerto de Liverpool**, utilizando buenas prácticas de automatización, el patrón **Page Object Model (POM)** y un enfoque **BDD**.

Se desarrollaron escenarios automatizados para:
- **Liverpool Web**
- **Liverpool Pocket (Android – App nativa)**

---

## 📌 Alcance de la prueba

Se implementaron **los siguientes casos de prueba automatizados**:

### 🌐 Liverpool Web
1. Búsqueda de producto  
2. Agregar producto al carrito  
3. Filtrar producto  

Este último script permite validar el flujo completo de navegación en productos:  
- **Zapatos de hombre**  
  - Botas  
  - Mocasines  
- **Perfumes**  
- **Electrónicos**  
  - Computadora Lenovo  
  - Pantalla Sony  
  - Xbox  

La obtención dinámica de datos desde archivos Excel permite que un solo script cubra todas las variantes solicitadas en la prueba técnica, garantizando flexibilidad y escalabilidad.

### 📱 Liverpool Pocket (Android)
3. Búsqueda de producto  
4. Agregar producto al carrito  

Cada caso incluye:
- Implementación automatizada usando **Page Object Model**  
- Evidencias de ejecución (reporte)  

---

# 🔎 Selenium – Cobertura de pruebas

Las pruebas automatizadas incluyen diferentes tipos de escenarios para garantizar calidad y robustez:

### ✅ Casos funcionales
Validan que el flujo principal se ejecute correctamente:
- Búsqueda de productos
- Filtrado por categorías
- Agregar productos al carrito
- Confirmación de compra

### ❌ Casos negativos
Pruebas diseñadas para validar el comportamiento ante errores o entradas inválidas:
- Intentar buscar un producto inexistente (ej. texto aleatorio)
- Filtrar en una categoría sin resultados
- Agregar al carrito un producto sin stock
- Intentar continuar la compra sin productos en el carrito

### ⚖️ Edge cases
Escenarios límite que ponen a prueba la estabilidad del sistema:
- Manejo de múltiples productos agregados al carrito en una sola sesión
- Filtrar productos con criterios muy específicos o combinados
- Validar comportamiento con cookies expiradas o sesión caducada
- Navegar rápidamente entre categorías para verificar que no se rompa el flujo

### ⚠️ Riesgos
Se identificaron riesgos asociados a la ejecución automatizada:
- **Cookies de sesión**: si el archivo `cookies.json` está mal exportado o contiene dominios incorrectos, la sesión no se podrá restaurar y el flujo fallará antes de llegar a la página de confirmación.
- Dependencia de datos externos: si los productos de prueba cambian de nombre o disponibilidad en el sitio real, los scripts pueden no encontrar coincidencias.
- Expiración de sesión: las cookies tienen fecha de expiración, por lo que deben regenerarse periódicamente.

## 🧰 Tecnologías utilizadas

### Web
- Framework: **Selenium**  
- Lenguaje: **C#**  
- Patrón: **Page Object Model (POM) / Variante personal (Brick-POM)**  
- Enfoque: **BDD**  
- Reportes: **Extent Reports**  

### Mobile
- **Appium**  
- **Android (App nativa)**  
- **NUnit**  
- **Page Object Model**  
- **BDD**  

---

## 📂 Estructura del proyecto
TestLab
├── Web
│ └── Liverpool
│ ├── BusinessProcesses
│ ├── Locators
│ ├── Methods
│ ├── Results
│ ├── Sections
│ ├── TestCases
│ └── TestData
│
├── Mobile
│ └── Android
│ └── Native
│ └── LiverpoolPocket
│ ├── BusinessProcesses
│ ├── Locators
│ ├── Methods
│ ├── Results
│ ├── Sections
│ ├── TestCases
│ └── TestData
├── Utilities

---

## ⚙️ Requisitos previos

### General
- **Git**
- **Visual Studio Code** o **Visual Studio**
- **.NET SDK**
- **Android Studio** (para pruebas móviles)
- **Node.js**
- **Appium**
- **JDK**

### Mobile (Appium)
- **Appium Server**
- **Android SDK**
- Dispositivo físico o emulador Android
- Variables de entorno configuradas:
  - `ANDROID_HOME`
  - `JAVA_HOME`

---

## 🧪 Instalación

1. Clonar el repositorio:
   ```bash
   git clone <URL_DEL_REPOSITORIO>
Abrir el proyecto en Visual Studio o Visual Studio Code

Restaurar dependencias:

dotnet restore
Verificar que el dispositivo Android esté conectado:

adb devices

▶️ Ejecución de pruebas
Desde el IDE (Visual Studio / VS Code)
Abrir la clase de pruebas deseada

Hacer clic derecho sobre el método [Test]

Seleccionar Run Test

Desde consola (opcional)
dotnet test

## 📊 Evidencias
Las evidencias de ejecución se generan automáticamente en la carpeta Results de cada aplicación:

Reportes en Extent Reports

Capturas de pantalla (en caso de fallo)

## 🔐 Manejo de sesión y cookies
Dado que Liverpool Web utiliza doble factor de autenticación (2FA), se asumió que la sesión ya está activa.
Para persistir la sesión en pruebas automatizadas:
- Se exportan las cookies de sesión desde el navegador en un archivo cookies.json.
- El proyecto incluye métodos para importar estas cookies al inicio de cada prueba.
- Esto permite ejecutar los escenarios sin necesidad de repetir el login ni el 2FA.

⚠️ Nota: Las cookies deben regenerarse periódicamente y nunca deben subirse a repositorios públicos.
En un entorno real, se recomienda usar un ambiente de staging o cuentas de prueba con bypass de 2FA.

## 📝 Notas importantes
Los datos de prueba se encuentran en archivos Excel dentro de la carpeta TestData de cada aplicación

Los selectores fueron manejados priorizando estabilidad y mantenibilidad

Los escenarios están escritos siguiendo buenas prácticas BDD

El proyecto está pensado para ser fácilmente escalable

👤 Autor
Francisco Nava (Frank)
Prueba técnica – Automatización de pruebas

Este framework de ejecución se encuentra alineado con la arquitectura de Frankenstein Test Lab, ya que comparte la misma lógica de orquestación y automatización de pruebas.
La diferencia principal es que esta versión está diseñada exclusivamente para ejecutarse desde el IDE, sin la capa visual ni el uso de Gherkin, lo que permite un enfoque más directo y técnico.
En esencia, reproduce la experiencia de ejecución con un par de clics, pero orientada a un entorno de desarrollo y validación interna.

---