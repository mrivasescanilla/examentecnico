
**Listado de decisiones que se tomaron en el desarrolo del examen**

1. Por temas de practicidad se decide por usar SqLite.
2. La columna Id de cada una de las tablas se deja como autoincremental.
3. Por mayor familiaridad con el framework se elige usar Angular.
4. Como no se exigía login se puede cambiar de usuario desde un combobox o select en la parte superior del sitio. 
5. El sitio va dejando log dentro del api en backend\src\HelpDesk.Api\logs\ 
6. En desarrollo, la base se crea y se llena con datos de ejemplo al iniciar la API.
7. Tomando en cuenta el punto 4 obviamente se deja una brecha de seguridad. Para que sitio sea llevable a producción se debería implementar login y jwt. 
8. Las validaciones están desde los dos lados , front y backend. Es más seguro, pero más costoso de cambiar. 
9. Columna email se deja como unique para que sea único por usuario. 
10. Angular : Signals sin librería de estado. Las pantallas no comparten datos que justifiquen algo como NgRx. 
11. El cambio de estado de los tickets solo podrá retroceder de uno en uno y cerrado ya no se puede volver a abrir.
12. Si el ticket cambió desde que se abrio, al editarlo recibes un 409 y no pisa los cambios del otro.
13. El usuario no puede modificar campos como createdBy o createdAt.
14. Búsqueda se hace automatica al usuario interactuar con cada uno de los elementos del formulario de los elementos de búsqueda, por tanto no se puso ningún botón "Búscar".
15. Como el front tiene configurado el proxy de desarrollo no fue necesario CORS en local,pero  para producción habría que resolverlo si api y front no estuvieran en el mismo dominio.
16. La arquitectura estaba condicionada por el examen en ambos casos, así que en este sentido no se decidio nada relevante. 
17. Identifica al usuario, pero no valida que hace o que puede hacer, cualquier usuario puede editar cualquier ticket.