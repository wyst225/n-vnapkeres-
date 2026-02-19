import express from "express";
import cors from "cors";
import pool from "./db.js";


const app = express();

app.use(cors());
app.use(express.json());

app.get("/", (req, res) => {
    res.json({ message: "API működik" });
});

app.listen(3001, () => {
    console.log("Szerver fut a 3001-es porton");
});

app.get("/nevnapok", async (req, res) => {
    const { honap, nap } = req.query;

    console.log(req.query);

    try {
        let query = "SELECT * FROM nevnap";
        let params = [];

        if (honap && nap) {
            query += " WHERE honap = ? AND nap = ?";
            params = [honap, nap];
        }

        const [rows] = await pool.query(query, params);
        res.json(rows);

    } catch (error) {
        res.status(500).json({ error: error.message });
    }
});



