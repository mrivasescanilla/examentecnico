# Decisiones de backend

1. Por temas de practicidad se decide por usar SqLite.
2. La columna Id de cada una de las tablas se deja como autoincremental.
3. El sitio va dejando log dentro del api en backend\src\HelpDesk.Api\logs\ 
4. En desarrollo, la base se crea y se llena con datos de ejemplo al iniciar la API.
5. Las validaciones están desde los dos lados , front y backend. Es más seguro, pero más costoso de cambiar. 
6. Columna email se deja como unique para que sea único por usuario. 
7. El cambio de estado de los tickets solo podrá retroceder de uno en uno y cerrado ya no se puede volver a abrir.
8. Si el ticket cambió desde que se abrio, al editarlo recibes un 409 y no pisa los cambios del otro.
9. Como el front tiene configurado el proxy de desarrollo no fue necesario CORS en local,pero  para producción habría que resolverlo si api y front no estuvieran en el mismo dominio.
10. La arquitectura estaba condicionada por el examen en ambos casos, así que en este sentido no se decidio nada relevante. 
11. Identifica al usuario, pero no prueba quién es, cualquier usuario puede editar cualquier ticket.
