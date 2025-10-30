import sql from 'mssql';

const config = {
  user: 'rbp',
  password: 'welcome13',
  server: 'localhost\\SQLEXPRESS',
  database: 'PlantDb',
  options: {
    encrypt: true,
    trustServerCertificate: true
  }
};

export default class PlantRepository 
{
    async getPlants() {
      try {
        
        const pool = await sql.connect(config);
        const result = await pool.request().query('SELECT TOP 10 * FROM Plants');      
        
        return result.recordset;
      
      } catch (error) {
        console.log('Database query error: ', error);
      }
      finally{
        sql.close();
      }
    }

    async createPlant(plant) {
      try {
        const pool = await sql.connect(config);


        const query = `INSERT INTO Plants (Id, Name, Species, LastWatered) VALUES ('{Guid.NewGuid()}', ${plant.name}, ${plant.species}, ${plant.lastWatered})`;
        const result = await pool.request().execute(query);

        return result
      } catch (error) {
        
      }
      finally{
        sql.close();
      }
    }
}
