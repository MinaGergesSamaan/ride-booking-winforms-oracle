 -- Users Table (Riders, Drivers, Admins)
CREATE TABLE users (
    id number(20) PRIMARY KEY,
    first_name VARCHAR(50) NOT NULL,
    last_name VARCHAR(50) NOT NULL,
    email VARCHAR(100) UNIQUE NOT NULL,
    phone VARCHAR(20) UNIQUE NOT NULL,
    role VARCHAR(10) NOT NULL
);

-- Vehicle Types Table
CREATE TABLE vehicle_types (
    id number PRIMARY KEY,
    name VARCHAR(50) UNIQUE NOT NULL,
    description varchar(50),
    base_fare DECIMAL(8,2) NOT NULL,
    cost_per_mile DECIMAL(8,2) NOT NULL,
    cost_per_minute DECIMAL(8,2) NOT NULL
);

-- Vehicles Table
CREATE TABLE vehicles (
    id number PRIMARY KEY,
    driver_id number NOT NULL,
    type_id number NOT NULL,
    model VARCHAR(50) NOT NULL,
    year number NOT NULL,
    license_plate VARCHAR(20) UNIQUE NOT NULL,
    color VARCHAR(20),
    FOREIGN KEY (driver_id) REFERENCES users(id) ON DELETE CASCADE,
    FOREIGN KEY (type_id) REFERENCES vehicle_types(id) ON DELETE CASCADE
);

-- Rides Table (Using separate latitude/longitude columns)
CREATE TABLE rides (
    id number PRIMARY KEY,
    rider_id number NOT NULL,
    driver_id number NOT NULL,
    vehicle_id number NOT NULL,
    pickup_loc varchar(50),
    dropoff_loc varchar(50),
    distance DECIMAL(8,2) NOT NULL,
    fare DECIMAL(8,2) NOT NULL,
    status VARCHAR(20) CHECK (status IN (
        'requested', 'accepted', 'in_progress', 
        'completed', 'canceled'
    )) NOT NULL,
    start_time TIMESTAMP,
    end_time TIMESTAMP,
    FOREIGN KEY (rider_id) REFERENCES users(id) ON DELETE CASCADE,
    FOREIGN KEY (driver_id) REFERENCES users(id) ON DELETE CASCADE,
    FOREIGN KEY (vehicle_id) REFERENCES vehicles(id) ON DELETE CASCADE
);

-- Payments Table
CREATE TABLE payments (
    id number PRIMARY KEY,
    ride_id number NOT NULL,
    amount DECIMAL(8,2) NOT NULL,
    payment_method VARCHAR(20) CHECK (payment_method IN (
        'credit_card', 'debit_card', 'paypal', 'wallet'
    )) NOT NULL,
    transaction_id VARCHAR(100) UNIQUE NOT NULL,
    status VARCHAR(20) CHECK (status IN (
        'pending', 'completed', 'refunded', 'failed'
    )) NOT NULL,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (ride_id) REFERENCES rides(id) ON DELETE CASCADE
);

-- Reviews Table
CREATE TABLE reviews (
    id number PRIMARY KEY,
    ride_id number NOT NULL,
    reviewer_id number NOT NULL,
    rating number CHECK (rating BETWEEN 1 AND 5) NOT NULL,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (ride_id) REFERENCES rides(id) ON DELETE CASCADE,
    FOREIGN KEY (reviewer_id) REFERENCES users(id) ON DELETE CASCADE
);

CREATE TABLE driver_locations (
    driver_id INT PRIMARY KEY,
    availability VARCHAR(20) NOT NULL,  -- Corrected spelling
    location VARCHAR(100) NOT NULL,
    last_updated TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    
    
    CONSTRAINT fk_driver 
        FOREIGN KEY (driver_id) 
        REFERENCES users(id)
);








INSERT INTO users VALUES (1, 'Patricia', 'Vasquez', 'cindyyoung@howell.biz', '8627379366', 'rider');
INSERT INTO users VALUES (2, 'Lori', 'Harris', 'pjoyce@hotmail.com', '(744)663-1096x7763', 'driver');
INSERT INTO users VALUES (3, 'Randall', 'Good', 'robinsonkimberly@yahoo.com', '572-576-3313x7736', 'driver');
INSERT INTO users VALUES (4, 'Daniel', 'Davis', 'jlove@hotmail.com', '192-639-7760x55529', 'driver');
INSERT INTO users VALUES (5, 'Rachel', 'Davidson', 'maxwelljanet@hopkins.com', '001-668-393-657', 'rider');
INSERT INTO users VALUES (6, 'Heather', 'Soto', 'anthonywarren@miller.com', '+1-088-673-6704', 'rider');
INSERT INTO users VALUES (7, 'Mark', 'Kelley', 'jamiekidd@davis.com', '(553)409-5738', 'rider');
INSERT INTO users VALUES (8, 'Joseph', 'Arias', 'mariajones@adkins-hernandez.net', '001-078-918-8333', 'driver');
INSERT INTO users VALUES (9, 'Samuel', 'Turner', 'wellssteven@faulkner.net', '085.239.8958', 'admin');
INSERT INTO users VALUES (10, 'Gregory', 'Avery', 'browntiffany@yahoo.com', '490.432.8241x34960', 'admin');
INSERT INTO Users VALUES(11, 'Michael', 'Johnson', 'michael.johnson@example.com', '5551234567', 'driver');
INSERT INTO Users VALUES(12, 'Sarah', 'Williams', 'sarah.williams@example.com', '5552345678', 'driver');
INSERT INTO Users VALUES(13, 'David', 'Brown', 'david.brown@example.com', '5553456789', 'driver');
INSERT INTO Users VALUES(14, 'Emily', 'Davis', 'emily.davis@example.com', '5554567890', 'driver');
INSERT INTO Users VALUES(15, 'James', 'Miller', 'james.miller@example.com', '5555678901', 'driver');
INSERT INTO Users VALUES(16, 'Jessica', 'Wilson', 'jessica.wilson@example.com', '5556789012', 'driver');
INSERT INTO Users VALUES(17, 'Robert', 'Moore', 'robert.moore@example.com', '5557890123', 'driver');
INSERT INTO Users VALUES(18, 'Daniel', 'Taylor', 'daniel.taylor@example.com', '5558901234', 'driver');
INSERT INTO Users VALUES(19, 'Laura', 'Anderson', 'laura.anderson@example.com', '5559012345', 'driver');
INSERT INTO Users VALUES(20, 'Kevin', 'Thomas', 'kevin.thomas@example.com', '5550123456', 'driver');
INSERT INTO Users VALUES(21, 'Oliviaaa', 'Jacksonn', 'olivia.jackson@example.com', '5551234567999', 'driver');
INSERT INTO Users VALUES(22, 'Brian', 'White', 'brian.white@example.com', '555234567328', 'driver');
INSERT INTO Users VALUES(23, 'Sophia', 'Harris', 'sophia.harris@example.com', '5552443456789', 'driver');
INSERT INTO Users VALUES(24, 'George', 'Martin', 'george.martin@example.com', '555456722891', 'driver');
INSERT INTO Users VALUES(25, 'Emma', 'Thompson', 'emma.thompson@example.com', '555567899912', 'driver');
INSERT INTO Users VALUES(26, 'Henry', 'Walker', 'henry.walker@example.com', '555676689123', 'driver');
INSERT INTO Users VALUES(27, 'Grace', 'Young', 'grace.young@example.com', '5557891555234', 'driver');
INSERT INTO Users VALUES(28, 'Anthony', 'Hall', 'anthony.hall@example.com', '552333358912345', 'driver');
INSERT INTO Users VALUES(29, 'Chloe', 'Allen', 'chloe.allen@example.com', '55591243456', 'driver');
INSERT INTO Users VALUES(30, 'Benjamin', 'King', 'benjamin.king@example.com', '5550234567', 'driver');
INSERT INTO Users VALUES(31, 'Olivia', 'Scott', 'olivia.scott@example.com', '5551345678', 'driver');
INSERT INTO Users VALUES(32, 'William', 'Green', 'william.green@example.com', '5552456789', 'driver');
INSERT INTO Users VALUES(33, 'Sophia', 'Adams', 'sophia.adams@example.com', '5553567890', 'driver');
INSERT INTO Users VALUES(34, 'James', 'Nelson', 'james.nelson@example.com', '5554678901', 'driver');
INSERT INTO Users VALUES(35, 'Emma', 'Baker', 'emma.baker@example.com', '5555789012', 'driver');
INSERT INTO Users VALUES(36, 'Alexander', 'Carter', 'alexander.carter@example.com', '5556890123', 'driver');
INSERT INTO Users VALUES(37, 'Mia', 'Mitchell', 'mia.mitchell@example.com', '5557901234', 'driver');
INSERT INTO Users VALUES(38, 'Benjamin', 'Perez', 'benjamin.perez@example.com', '5558012345', 'driver');
INSERT INTO Users VALUES(39, 'Charlotte', 'Roberts', 'charlotte.roberts@example.com', '5559123456', 'driver');
INSERT INTO Users VALUES(40, 'Daniel', 'Turner', 'daniel.turner@example.com', '5550234568', 'driver');




INSERT INTO vehicle_types VALUES (1, 'Economy', 'Basic ride', 5.00, 1.50, 0.25);
INSERT INTO vehicle_types VALUES (2, 'Premium', 'Luxury ride', 10.00, 2.50, 0.50);
insert into vehicle_types values (3,'SUV','spacious ride',8.00,2.00,0.35);




INSERT INTO vehicles VALUES (1, 2, 2, 'Hope Vote', 2023, '2YZ 112', 'DarkGoldenRod');
INSERT INTO vehicles VALUES (2, 2, 1, 'Might Herself', 2020, '39RD9', 'DarkSlateGray');
INSERT INTO vehicles VALUES (3, 9, 1, 'Customer Fly', 2017, '022-UMXJ', 'DarkTurquoise');
INSERT INTO vehicles VALUES (4, 4, 2, 'Threat Clearly', 2023, '09ZV9', 'MediumTurquoise');
INSERT INTO vehicles VALUES (5, 4, 2, 'Time Away', 2015, 'GUL-6345', 'SlateGray');
INSERT INTO vehicles VALUES (6, 2, 3, 'Order Large', 2016, '6-V1483', 'Gold');
INSERT INTO vehicles VALUES (7, 4, 3, 'Third Fight', 2023, 'MRG-6642', 'Peru');
INSERT INTO vehicles VALUES (8, 3, 1, 'Loss Trip', 2018, 'XXW 346', 'LightSeaGreen');
INSERT INTO vehicles VALUES (9, 3, 3, 'Listen Personal', 2017, 'BTV-379', 'GoldenRod');
INSERT INTO vehicles VALUES (10, 3, 3, 'Find Worry', 2020, 'UFS 260', 'MediumBlue');
INSERT INTO vehicles VALUES (11, 11, 2, 'Toyota Camry', 2022, 'ABC 123', 'MidnightBlue');
INSERT INTO vehicles VALUES (12, 12, 3, 'Honda Accord', 2021, 'XYZ 789', 'Silver');
INSERT INTO vehicles VALUES (13, 13, 2, 'Ford Mustang', 2023, 'DEF 456', 'Red');
INSERT INTO vehicles VALUES (14, 14, 1, 'Chevrolet Suburban', 2020, 'GHI 789', 'Black');
INSERT INTO vehicles VALUES (15, 15, 2, 'Tesla Model 3', 2023, 'JKL 012', 'White');
INSERT INTO vehicles VALUES (16, 16, 1, 'Nissan Altima', 2021, 'MNO 345', 'Gray');
INSERT INTO vehicles VALUES (17, 17, 2, 'BMW 3 Series', 2022, 'PQR 678', 'Blue');
INSERT INTO vehicles VALUES (18, 19, 2, 'Toyota Camry', 2022, 'ABC 1234', 'MidnightBlue');
INSERT INTO vehicles VALUES (19, 20, 3, 'Honda Accord', 2021, 'XYZ 78944', 'Silver');
INSERT INTO vehicles VALUES (20, 21, 2, 'Ford Mustang', 2023, 'DEF 45699', 'Red');
INSERT INTO vehicles VALUES (21, 22, 1, 'Toyota Camry', 2020, 'GHI 7893', 'Black');
INSERT INTO vehicles VALUES (22, 24, 2, 'Toyota Camry', 2023, 'JKL 0122', 'White');
INSERT INTO vehicles VALUES (23, 26, 1, 'Toyota Camry', 2021, 'MNO 3453', 'Gray');
INSERT INTO vehicles VALUES (24, 27, 2, 'Ford Mustang', 2022, 'PQR 6781', 'Blue');  

INSERT INTO vehicles VALUES (25, 28, 2, 'Toyota Camry', 2022, 'ABC 12333', 'MidnightBlue');
INSERT INTO vehicles VALUES (26, 29, 3, 'Honda Accord', 2021, 'XYZ 7839', 'Silver');
INSERT INTO vehicles VALUES (27, 30, 2, 'Ford Mustang', 2023, 'DEF 4536', 'Red');
INSERT INTO vehicles VALUES (28, 31, 2, 'Toyota Corolla', 2021, 'EGY 2968', 'White');
INSERT INTO vehicles VALUES (29, 32, 3, 'Honda Civic', 2022, 'EGY 3074', 'Black');
INSERT INTO vehicles VALUES (30, 33, 2, 'Chevrolet Malibu', 2023, 'EGY 3182', 'Silver');
INSERT INTO vehicles VALUES (31, 34, 2, 'Nissan Altima', 2022, 'EGY 3249', 'Blue');
INSERT INTO vehicles VALUES (32, 35, 1, 'Hyundai Elantra', 2021, 'EGY 3356', 'Red');
INSERT INTO vehicles VALUES (33, 36, 2, 'Kia Optima', 2023, 'EGY 3461', 'White');
INSERT INTO vehicles VALUES (34, 37, 3, 'Volkswagen Jetta', 2022, 'EGY 3573', 'Black');
INSERT INTO vehicles VALUES (35, 38, 2, 'BMW 3 Series', 2023, 'EGY 3684', 'Blue');
INSERT INTO vehicles VALUES (36, 39, 2, 'Mercedes C-Class', 2022, 'EGY 3792', 'Silver');
INSERT INTO vehicles VALUES (37, 40, 3, 'Audi A4', 2021, 'EGY 3865', 'Black');
INSERT INTO vehicles VALUES (38, 41, 2, 'Lexus ES', 2023, 'EGY 3971', 'White');
INSERT INTO vehicles VALUES (39, 42, 2, 'Tesla Model 3', 2022, 'EGY 4083', 'Red');





INSERT INTO rides VALUES (1, 5, 4, 2, 'West Christopherburgh', 'East Erikatown', 10.39, 28.42, 'completed', TO_TIMESTAMP('2025-04-11 15:27:43', 'YYYY-MM-DD HH24:MI:SS'), TO_TIMESTAMP('2025-04-11 16:21:43', 'YYYY-MM-DD HH24:MI:SS'));
INSERT INTO rides VALUES (2, 1, 3, 2, 'Lindseymouth', 'Andersonside', 5.55, 28.63, 'accepted', TO_TIMESTAMP('2025-04-16 13:01:38', 'YYYY-MM-DD HH24:MI:SS'), TO_TIMESTAMP('2025-04-16 13:31:38', 'YYYY-MM-DD HH24:MI:SS'));
INSERT INTO rides VALUES (3, 7, 3, 1, 'Ambertown', 'Carterport', 4.66, 11.01, 'canceled', TO_TIMESTAMP('2025-04-10 01:55:51', 'YYYY-MM-DD HH24:MI:SS'), TO_TIMESTAMP('2025-04-10 02:23:51', 'YYYY-MM-DD HH24:MI:SS'));
INSERT INTO rides VALUES (4, 7, 4, 3, 'Laurenshire', 'Johnsonchester', 8.98, 22.21, 'canceled', TO_TIMESTAMP('2025-04-12 10:05:34', 'YYYY-MM-DD HH24:MI:SS'), TO_TIMESTAMP('2025-04-12 10:11:34', 'YYYY-MM-DD HH24:MI:SS'));
INSERT INTO rides VALUES (5, 7, 2, 4, 'South Thomasmouth', 'South Alice', 3.97, 12.11, 'requested', TO_TIMESTAMP('2025-04-12 16:23:01', 'YYYY-MM-DD HH24:MI:SS'), TO_TIMESTAMP('2025-04-12 16:43:01', 'YYYY-MM-DD HH24:MI:SS'));
INSERT INTO rides VALUES (6, 5, 8, 1, 'Graychester', 'West Jordanview', 4.63, 34.24, 'canceled', TO_TIMESTAMP('2025-04-10 00:35:11', 'YYYY-MM-DD HH24:MI:SS'), TO_TIMESTAMP('2025-04-10 01:09:11', 'YYYY-MM-DD HH24:MI:SS'));
INSERT INTO rides VALUES (7, 6, 3, 2, 'North Williambury', 'Marissaport', 3.04, 41.78, 'requested', TO_TIMESTAMP('2025-04-12 19:27:29', 'YYYY-MM-DD HH24:MI:SS'), TO_TIMESTAMP('2025-04-12 19:47:29', 'YYYY-MM-DD HH24:MI:SS'));
INSERT INTO rides VALUES (8, 6, 8, 2, 'Caldwellchester', 'Judyland', 9.18, 29.93, 'requested', TO_TIMESTAMP('2025-04-07 23:38:36', 'YYYY-MM-DD HH24:MI:SS'), TO_TIMESTAMP('2025-04-07 23:59:36', 'YYYY-MM-DD HH24:MI:SS'));
INSERT INTO rides VALUES (9, 6, 4, 3, 'Erinbury', 'New Charles', 2.38, 32.35, 'in_progress', TO_TIMESTAMP('2025-04-15 08:49:23', 'YYYY-MM-DD HH24:MI:SS'), TO_TIMESTAMP('2025-04-15 09:34:23', 'YYYY-MM-DD HH24:MI:SS'));
INSERT INTO rides VALUES (10, 5, 8, 7, 'Edwardport', 'West Jamieberg', 4.70, 20.39, 'accepted', TO_TIMESTAMP('2025-04-14 07:23:53', 'YYYY-MM-DD HH24:MI:SS'), TO_TIMESTAMP('2025-04-14 07:57:53', 'YYYY-MM-DD HH24:MI:SS'));




INSERT INTO payments VALUES (1, 1, 28.42, 'wallet', 'f64417dd-d8e5-46b3-8482-dabcbc71f9e6', 'failed', TO_TIMESTAMP('2025-04-09 05:23:47', 'YYYY-MM-DD HH24:MI:SS'));
INSERT INTO payments VALUES (2, 2, 28.63, 'credit_card', '66ff577c-3696-4d5e-8258-f57ff2f680cf', 'refunded', TO_TIMESTAMP('2025-04-13 10:22:21', 'YYYY-MM-DD HH24:MI:SS'));
INSERT INTO payments VALUES (3, 3, 11.01, 'credit_card', '9480b940-006c-4880-bcf5-59f1d0f8f9bb', 'completed', TO_TIMESTAMP('2025-04-11 14:31:35', 'YYYY-MM-DD HH24:MI:SS'));
INSERT INTO payments VALUES (4, 4, 22.21, 'wallet', '807b9890-2a5d-43b2-9b6a-dbd558fb3839', 'failed', TO_TIMESTAMP('2025-04-14 09:06:55', 'YYYY-MM-DD HH24:MI:SS'));
INSERT INTO payments VALUES (5, 5, 12.11, 'debit_card', '89c212c2-adba-49c5-97a9-dfb95cd40aa6', 'failed', TO_TIMESTAMP('2025-04-11 07:28:33', 'YYYY-MM-DD HH24:MI:SS'));
INSERT INTO payments VALUES (6, 6, 34.24, 'debit_card', '948e7958-6f5f-4ceb-adae-3bcb612f82c9', 'failed', TO_TIMESTAMP('2025-04-13 19:41:32', 'YYYY-MM-DD HH24:MI:SS'));INSERT INTO reviews VALUES (1, 1, 5, 5, TO_TIMESTAMP('2025-04-13 17:53:58', 'YYYY-MM-DD HH24:MI:SS'));



INSERT INTO reviews VALUES (2, 2, 7, 2, TO_TIMESTAMP('2025-04-09 19:10:23', 'YYYY-MM-DD HH24:MI:SS'));
INSERT INTO reviews VALUES (3, 3, 1, 5, TO_TIMESTAMP('2025-04-14 19:41:39', 'YYYY-MM-DD HH24:MI:SS'));
INSERT INTO reviews VALUES (4, 4, 6, 4, TO_TIMESTAMP('2025-04-08 03:23:35', 'YYYY-MM-DD HH24:MI:SS'));
INSERT INTO reviews VALUES (5, 5, 5, 4, TO_TIMESTAMP('2025-04-11 14:08:47', 'YYYY-MM-DD HH24:MI:SS'));







INSERT INTO driver_locations (driver_id, availability, location) 
VALUES (11, 'Available', 'Nasr City');

INSERT INTO driver_locations (driver_id, availability, location) 
VALUES (12, 'Busy', 'Nasr City');

INSERT INTO driver_locations (driver_id, availability, location) 
VALUES (13, 'Available', 'New Cairo');

INSERT INTO driver_locations (driver_id, availability, location) 
VALUES (14, 'Available', 'New Cairo');

INSERT INTO driver_locations (driver_id, availability, location) 
VALUES (15, 'Available', 'Hegaz');

INSERT INTO driver_locations (driver_id, availability, location) 
VALUES (16, 'Busy', 'New Cairo');


INSERT INTO driver_locations (driver_id, availability, location) 
VALUES (17, 'Available', 'Madinty');

INSERT INTO driver_locations (driver_id, availability, location) 
VALUES (8, 'Available', 'Madinty');
INSERT INTO driver_locations (driver_id, availability, location)
VALUES (4, 'Available', 'Obour');

INSERT INTO driver_locations (driver_id, availability, location)
VALUES (3, 'Busy', 'Hegaz');

INSERT INTO driver_locations (driver_id, availability, location)
VALUES (2, 'Available', 'Nasr City');
INSERT INTO driver_locations (driver_id, availability, location) 
VALUES (19, 'Available', 'Madinty');

INSERT INTO driver_locations (driver_id, availability, location) 
VALUES (20, 'Available', 'Madinty');
INSERT INTO driver_locations (driver_id, availability, location)
VALUES (21, 'Available', 'Obour');

INSERT INTO driver_locations (driver_id, availability, location)
VALUES (22, 'Busy', 'Hegaz');

INSERT INTO driver_locations (driver_id, availability, location)
VALUES (24, 'Available', 'Nasr City');
INSERT INTO driver_locations (driver_id, availability, location) 
VALUES (26, 'Available', 'Madinty');

INSERT INTO driver_locations (driver_id, availability, location) 
VALUES (27, 'Available', 'Madinty');
INSERT INTO driver_locations (driver_id, availability, location)
VALUES (28, 'Available', 'Obour');

INSERT INTO driver_locations (driver_id, availability, location)
VALUES (29, 'Busy', 'Hegaz');


INSERT INTO driver_locations (driver_id, availability, location)
VALUES (30, 'Available', 'Hegaz');

INSERT INTO driver_locations (driver_id, availability, location)
VALUES (2, 'Available', 'Nasr City');
INSERT INTO driver_locations (driver_id, availability, location) 
VALUES (17, 'Available', 'Madinty');

INSERT INTO driver_locations (driver_id, availability, location) 
VALUES (8, 'Available', 'Madinty');
INSERT INTO driver_locations (driver_id, availability, location)
VALUES (4, 'Available', 'Obour');

INSERT INTO driver_locations (driver_id, availability, location)
VALUES (3, 'Busy', 'Hegaz');

INSERT INTO driver_locations (driver_id, availability, location)
VALUES (2, 'Available', 'Nasr City');
INSERT INTO driver_locations (driver_id, availability, location) VALUES (31, 'Available', 'Madinty');
INSERT INTO driver_locations (driver_id, availability, location) VALUES (32, 'Available', 'Madinty');
INSERT INTO driver_locations (driver_id, availability, location) VALUES (33, 'Available', 'Obour');
INSERT INTO driver_locations (driver_id, availability, location) VALUES (34, 'Busy', 'Hegaz');
INSERT INTO driver_locations (driver_id, availability, location) VALUES (35, 'Available', 'Nasr City');
INSERT INTO driver_locations (driver_id, availability, location) VALUES (36, 'Available', 'Madinty');
INSERT INTO driver_locations (driver_id, availability, location) VALUES (37, 'Available', 'Madinty');
INSERT INTO driver_locations (driver_id, availability, location) VALUES (38, 'Available', 'Obour');
INSERT INTO driver_locations (driver_id, availability, location) VALUES (39, 'Busy', 'Hegaz');
INSERT INTO driver_locations (driver_id, availability, location) VALUES (40, 'Available', 'Hegaz');






update vehicles
set model='Toyota Camry'
where id=1 or id=3 or id=4 or id=5;
update vehicles
set model='Honda Accord'
where id=2 or id=6 or id=7 or id=12;
update vehicles
set model='Ford Mustang'
where id=8 or id=10 or id=9;
update vehicles
set model='Nissan Altima'
where id=14 or id=15 or id=16 or id=17;



update users
set role='rider'
where id=23 or id=25 or id=18;





commit;

CREATE TABLE locations (
    dropoff VARCHAR(50),
    pickup VARCHAR(50),
    miles INT
);

INSERT INTO locations (dropoff, pickup, miles) VALUES('Nasr City', 'Madinty', 90);
INSERT INTO locations (dropoff, pickup, miles) VALUES('Nasr City', 'Obour', 25);
INSERT INTO locations (dropoff, pickup, miles) VALUES('Nasr City', 'Hegaz', 18);
INSERT INTO locations (dropoff, pickup, miles) VALUES('Nasr City', 'New Cairo', 12);
INSERT INTO locations (dropoff, pickup, miles) VALUES('Madinty', 'Nasr City', 92);
INSERT INTO locations (dropoff, pickup, miles) VALUES('Madinty', 'Obour', 15);
INSERT INTO locations (dropoff, pickup, miles) VALUES('Madinty', 'Hegaz', 30);
INSERT INTO locations (dropoff, pickup, miles) VALUES('Madinty', 'New Cairo', 45);
INSERT INTO locations (dropoff, pickup, miles) VALUES('Obour', 'Nasr City', 26);
INSERT INTO locations (dropoff, pickup, miles) VALUES('Obour', 'Madinty', 16);
INSERT INTO locations (dropoff, pickup, miles) VALUES('Obour', 'Hegaz', 50);
INSERT INTO locations (dropoff, pickup, miles) VALUES('Obour', 'New Cairo', 22);
INSERT INTO locations (dropoff, pickup, miles) VALUES('Hegaz', 'Nasr City', 19);
INSERT INTO locations (dropoff, pickup, miles) VALUES('Hegaz', 'Madinty', 72);
INSERT INTO locations (dropoff, pickup, miles) VALUES('Hegaz', 'Obour', 52);
INSERT INTO locations (dropoff, pickup, miles) VALUES('Hegaz', 'New Cairo', 80);
INSERT INTO locations (dropoff, pickup, miles) VALUES('New Cairo', 'Nasr City', 70);
INSERT INTO locations (dropoff, pickup, miles) VALUES('New Cairo', 'Madinty', 46);
INSERT INTO locations (dropoff, pickup, miles) VALUES('New Cairo', 'Obour', 48);
INSERT INTO locations (dropoff, pickup, miles) VALUES('New Cairo','Hegaz',85);
commit;

CREATE SEQUENCE seq
START WITH 15
INCREMENT BY 1;

CREATE SEQUENCE seq1
START WITH 15
INCREMENT BY 1;






















create or replace
PROCEDURE get_payments_by_status (
    p_status IN  VARCHAR2,
    p_result OUT SYS_REFCURSOR
)
AS
BEGIN
    OPEN p_result FOR
    SELECT id
    FROM payments
    WHERE status = p_status;
END;
--The admin enters a payment status (failed, completed) and it returns the payment ids of this status















create or replace
PROCEDURE get_payment_info (
    p_id      IN  NUMBER,
    p_amount  OUT NUMBER
)
AS
BEGIN
    SELECT amount
    INTO p_amount
    FROM payments
    WHERE id = p_id;
END;
--The admin enters a payment id and it returns the fees of this payment
















1. Users Table (users)
Purpose: Stores all user types—riders, drivers, and admins.
Primary Key: id
Attributes: Includes personal information and user role.
Relationships:
One-to-Many with vehicles: A driver (user) can register multiple vehicles.
One-to-Many with rides (as rider_id and driver_id): A user can take or drive multiple rides.
One-to-Many with reviews: A user can submit multiple reviews.
One-to-One with driver_locations: A driver can have one current location entry.

2. Vehicle Types Table (vehicle_types)
Purpose: Defines vehicle categories .
Primary Key: id
Relationships:
One-to-Many with vehicles: Each vehicle belongs to one vehicle type.

3. Vehicles Table (vehicles)
Purpose: Stores individual vehicle data.
Primary Key: id
Foreign Keys:
driver_id references users(id) (ON DELETE CASCADE)
type_id references vehicle_types(id) (ON DELETE CASCADE)
Relationships:
Many-to-One with users: Each vehicle is driven by one user.
Many-to-One with vehicle_types: Each vehicle has one type.
One-to-Many with rides: A vehicle can be used for many rides.

4. Rides Table (rides)
Purpose: Tracks all rides.
Primary Key: id
Foreign Keys:
rider_id references users(id) (ON DELETE CASCADE)
driver_id references users(id) (ON DELETE CASCADE)
vehicle_id references vehicles(id) (ON DELETE CASCADE)
Relationships:
Many-to-One with users: One rider and one driver per ride.
Many-to-One with vehicles: One vehicle per ride.
One-to-One with payments: Each ride has a single payment record.
One-to-Many with reviews: A ride may have one or more reviews.

5. Payments Table (payments)
Purpose: Manages all payment records.
Primary Key: id
Foreign Key:
ride_id references rides(id) (ON DELETE CASCADE)
Relationships:
One-to-One with rides: Each ride corresponds to one payment record.

6. Reviews Table (reviews)
Purpose: Stores user-submitted feedback about rides.
Primary Key: id
Foreign Keys:
ride_id references rides(id) (ON DELETE CASCADE)
reviewer_id references users(id) (ON DELETE CASCADE)
Relationships:
Many-to-One with users: Each review is written by one user.
Many-to-One with rides: Each review is linked to one ride.



