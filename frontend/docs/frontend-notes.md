**Notas del frontend**

**Cómo corre**

La API debe estar en http://localhost:5080 y la interfaz se abre en http://localhost:4200  

Desde una consola en la carpeta del front ejecutar 

npm install
npm start 


**Estructura de carpetas**
```
src/app/
  core/               
    tickets.service.ts       Llamadas a la API
    user.interceptor.ts      Agrega el header X-User
    error.interceptor.ts     Convierte las fallas HTTP en ApiError
    api-error.ts             Mensajes para el usuario según el código
    models.ts                Tipos, etiquetas, límites y transiciones
  shared/             Componentes reutilizables: campo de texto, badges, paginación, skeleton, errores
  features/tickets/   Listado, creación, detalle y comentarios
```

**Decisiones**

-Por mayor familiaridad con el framework se elige usar Angular.
-Como no se exigía login se puede cambiar de usuario desde un combobox o select en la parte superior del sitio. 
-Las validaciones están desde los dos lados , front y backend. Es más seguro, pero más costoso de cambiar. 
-Se centralizó el manejo de errores en un interceptor. Las pantallas reciben siempre el mismo tipo de error y solo deciden dónde mostrarlo, así no se repite esa lógica.
-Angular : Signals sin librería de estado. Las pantallas no comparten datos que justifiquen algo como NgRx. 
-El cambio de estado de los tickets solo podrá retroceder de uno en uno y cerrado ya no se puede volver a abrir.
-Si el ticket cambió desde que se abrio, al editarlo recibes un 409 y no pisa los cambios del otro.
-El usuario no puede modificar campos como createdBy o createdAt.

**Mejoras futuras**

-Caché de consultas: Hoy volver al listado de tickets lo carga de nuevo. Se podría mostrar lo último cargado mientras se actualiza.
-Actualizaciones optimistas: Mostrar el comentario o el nuevo estado de inmediato y revertirlo si la API lo rechaza.
-Autenticación real: Reemplazar el selector por un login con JWT. 

