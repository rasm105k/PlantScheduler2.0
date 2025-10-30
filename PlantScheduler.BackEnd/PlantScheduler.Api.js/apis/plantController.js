import express from 'express';
import PlantRepository from '../repositories/plantRepository.js';

const app = express()
app.use(express.json());
const port = 5000

let plantRepository = new PlantRepository(); 
app.get('/api/getAllPlants', async (req, res) => {
    
    var plants = await plantRepository.getPlants();

    res.json(plants)
})


app.post('/createPlant', (req, res) => {

    const json = req.body;
    res.json({ message: 'Data received successfully', data: json });
});

app.listen(port, () => {
  console.log(`Starting app on port ${port}`)
})