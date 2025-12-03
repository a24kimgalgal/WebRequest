let express = require('express');
const app = express();
const PORT = process.env.PORT || 5001;

app.get('/hello', (req, res) => {
    console.log(' Petició GET /hello rebuda');
    res.send('Hello world des del servidor Node!');
});

let server;
try {
    server = app.listen(PORT, () => {
    console.log(`Servidor HTTP iniciat a http://localhost:${PORT}`);
});
    server.on('error', (err) => {
    console.error('Error al servidor HTTP:', err);
});
} catch (err) {
    console.error('Error en executar app.listen:', err);
}

app.get('/user', (req, res) => {
console.log('Petició GET /user rebuda');
const users = [
{ name: 'Pol', age: 37 },
{ name: 'Laia', age: 29 },
{ name: 'Joan', age: 42 },
{ name: 'Marta', age: 31 },
{ name: 'Arnau', age: 25 },
{ name: 'Clara', age: 34 },
{ name: 'Sergi', age: 40 },
{ name: 'Núria', age: 28 },
{ name: 'Eric', age: 22 },
{ name: 'Júlia', age: 36 },
{ name: 'Marc', age: 30 },
{ name: 'Elena', age: 41 },
{ name: 'Roger', age: 33 },
{ name: 'Aina', age: 27 },
{ name: 'Víctor', age: 39 },
{ name: 'Carla', age: 26 }];
const randomUser = users[Math.floor(Math.random() * users.length)];
res.json(randomUser);
});