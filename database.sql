BEGIN;

CREATE TABLE IF NOT EXISTS student (
    id SERIAL PRIMARY KEY,
    first_name VARCHAR(50),
    last_name VARCHAR(50),
    birthdate DATE,
    email VARCHAR(100),
    address VARCHAR(200)
);

INSERT INTO student (first_name, last_name, birthdate, address, email)
SELECT seed.first_name, seed.last_name, seed.birthdate, seed.address, seed.email
FROM (VALUES
    ('Cherifa', 'Haddad', DATE '2005-10-22', 'city 1024 Logts Djenane Sfari Alger', 'cherifa.haddad@ensia.edu.dz'),
    ('Amina', 'Larbi', DATE '2006-12-13', 'city 2000 Logts Ain Naadja Alger', 'amina.larbi@ensia.edu.dz'),
    ('Hayat', 'Ouali', DATE '2005-11-04', 'city 3000 Logts Bach Djerrah Alger', 'hayat.ouali@ensia.edu.dz'),
    ('Hayat', 'O', DATE '2005-11-04', 'city 3000 Logts Bach Djerrah Alger', 'hayat.ouali@ensia.edu.dz'),
    ('Leila', 'Ait Aoudia', DATE '2004-04-11', 'city 1000 Logts Belle Vue Alger', 'leila.aitaoudia@ensia.edu.dz'),
    ('Farah', 'Zidani', DATE '2004-06-12', 'city 100 Logts Jolie Vue Alger', 'farah.zidani@ensia.edu.dz'),
    ('Nesrine', 'Oukali', DATE '2004-07-28', 'city 200 Logts Rue Hassiba Alger', 'nesrine.oukali@ensia.edu.dz'),
    ('Lamisse', 'Chaabane', DATE '2003-03-15', 'city 301 Logts Belle Court Alger', 'lamisse.chaabane@ensia.edu.dz'),
    ('Sabrina', 'Ben Aissi', DATE '2004-03-23', 'city 2030 Logts Ben Aknoun Alger', 'sabrina.benaissi@ensia.edu.dz'),
    ('Sabrina', 'Ben Aissi', DATE '2004-03-23', 'city 2030 Logts Ben Aknoun Alger', 'sabrina.benaissi@ensia.edu.dz'),
    ('Zahra', 'Saoudi', DATE '2006-02-17', 'city 190 Logts Bir Khadem Alger', 'zahra.saoudi@ensia.edu.dz'),
    ('Sabrina', 'Ben Aissi', DATE '2004-03-23', 'city 2030 Logts Ben Aknoun Alger', 'sabrina.benaissi@ensia.edu.dz'),
    ('Wardia', 'Khaldi', DATE '2003-05-06', 'city 1024 Logts Sidi Abdellah Alger', 'wardia.khaldi@ensia.edu.dz'),
    ('Sabrina', 'Ben Aissi', DATE '2004-03-23', 'city 2030 Logts Ben Aknoun Alger', 'sabrina.benaissi@ensia.edu.dz')
) AS seed(first_name, last_name, birthdate, address, email)
WHERE NOT EXISTS (SELECT 1 FROM student);

COMMIT;
