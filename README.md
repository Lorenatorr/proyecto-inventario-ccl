# Sistema de Control de Inventario - CCL

¡Hola! Bienvenido a este proyecto. Este sistema sirve para llevar el control de los productos de un almacén o tienda. Permite iniciar sesión, ver la lista de productos y registrar cuándo entran o salen artículos.

---

##  ¿Qué necesitamos en la computadora antes de empezar?

Para que este sistema funcione, tu computadora necesita tener tres programas instalados (si ya los tienes, puedes saltar este paso):
1. **Node.js** (Necesario para que funcione la parte visual o web).
2. **PostgreSQL** (El programa donde se guardan los datos, nuestra base de datos).
3. Un editor de código, como **Visual Studio Code** (para ver y ejecutar el código).

---

## Paso 1: Configurar la Base de Datos en PostgreSQL

Primero tenemos que crear el "lugar" (base de datos) y la tabla donde se guardará la información de los productos.

1. Abre tu gestor de bases de datos (como **DBeaver** o **pgAdmin**) y conéctate a tu servidor local de PostgreSQL.
2. **Crear la Base de Datos:**
   - Haz clic derecho en el servidor o en "Databases" > **Create** > **Database...**
   - Ponle exactamente de nombre: `inventario_ccl` y guárdala.
3. **Crear la Tabla de Productos:**
   - Abre la base de datos `inventario_ccl` que acabas de crear.
   - Abre una pestaña de consola SQL (SQL Editor / Script) y pega el siguiente código para crear la tabla y sus columnas (Id, Nombre y Cantidad):

Markdown

```sql
CREATE TABLE Productos (
    Id SERIAL PRIMARY KEY,
    Nombre TEXT NOT NULL,
    Cantidad INTEGER NOT NULL
);
--------------------------------------------------
#Paso 2: Descargar el proyecto a tu computadora

Para clonar el código desde el repositorio:

    Abre tu terminal (o consola) en la carpeta donde quieras guardar el proyecto (por ejemplo, en el Escritorio).

    Ejecuta el siguiente comando para descargar el proyecto:

Bash

git clone [https://github.com/Lorenatorr/proyecto-inventario-ccl.git](https://github.com/Lorenatorr/proyecto-inventario-ccl.git)

 Paso 3: Encender el "Cerebro" del sistema (Backend)

La parte trasera (backend) es la que se comunica con la base de datos y procesa la información.

    Abre la carpeta del proyecto en tu terminal o en Visual Studio Code.

    Busca un archivo llamado appsettings.json (está dentro de la carpeta Inventario.API).

    Ahí dentro, busca la línea que dice "DefaultConnection" (o la cadena de conexión de PostgreSQL) y cambia el usuario y la contraseña por los que tú usas en tu PostgreSQL local.

    Abre una terminal en la carpeta Inventario.API y escribe el siguiente comando para arrancar la API:

Bash

dotnet run

    Nota: Sabrás que todo va bien si la terminal te dice que está corriendo en una dirección como http://localhost:5013. ¡No cierres esta ventana de la terminal!

Paso 4: Encender la "Pantalla" (Frontend / Web)

Esta es la parte visual con la que interactúas en el navegador.

    Abre una nueva ventana o pestaña de la terminal.

    Entra a la carpeta web escribiendo:

Bash

cd inventario-web

    Instala las herramientas y dependencias necesarias escribiendo:

Bash

npm install

    Ahora, arranca la página web con:

Bash

ng serve

    Abre tu navegador de internet favorito (como Google Chrome), escribe en la barra de direcciones http://localhost:4200 y presiona Enter. ¡Ya deberías ver la página funcionando!

¿Cómo entrar al sistema?

Una vez que la página abra en tu navegador, te pedirá un inicio de sesión:

    Usuario: admin

    Contraseña: 123456
