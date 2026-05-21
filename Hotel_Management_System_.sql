CREATE DATABASE Hotel_Management_System_
USE Hotel_Management_System_

-- Create Customers
CREATE TABLE Customers (
    CustomerId INT IDENTITY(1,1) PRIMARY KEY,
    FullName VARCHAR(100) NOT NULL,
    Gender VARCHAR(10),
    PhoneNumber VARCHAR(20),
    Email VARCHAR(100),
    Address VARCHAR(200)
);

-- Create RoomTypes
CREATE TABLE RoomTypes (
    RoomTypeID INT IDENTITY(1,1) PRIMARY KEY,
    RoomTypeName VARCHAR(50) NOT NULL
);

-- Create Rooms
CREATE TABLE Rooms (
    RoomId INT IDENTITY(1,1) PRIMARY KEY,
    RoomNumber VARCHAR(10) UNIQUE NOT NULL,
    RoomTypeID INT NOT NULL,
    Capacity INT,
    PricePerNight DECIMAL(10,2),
    IsAvaliable BIT DEFAULT 1,

    FOREIGN KEY (RoomTypeID) REFERENCES RoomTypes(RoomTypeID)
);

-- Create Bookings
CREATE TABLE Bookings (
    BookingId INT IDENTITY(1,1) PRIMARY KEY,
    CustomerId INT NOT NULL,
    RoomId INT NOT NULL,
    IDProofType VARCHAR(50),
    IDProofTypeNo VARCHAR(50),
    IDProofURL VARCHAR(200),
    CheckInDate DATE,
    CheckOutDate DATE,
    NumberOfGuests INT,
    NumberOfChildrens INT,
    TotalAmount DECIMAL(10,2),
    DiscountAmount DECIMAL(10,2),
    BookingStatus VARCHAR(20),

    FOREIGN KEY (CustomerId) REFERENCES Customers(CustomerId),
    FOREIGN KEY (RoomId) REFERENCES Rooms(RoomId)
);

-- Payments
CREATE TABLE Payments (
    PaymentId INT IDENTITY(1,1) PRIMARY KEY,
    BookingId INT NOT NULL,
    PaymentDate DATE,
    AmountPaid DECIMAL(10,2),
    PaymentMode VARCHAR(50),

    FOREIGN KEY (BookingId) REFERENCES Bookings(BookingId)
);

CREATE TABLE Staff (
    StaffId INT IDENTITY(1,1) PRIMARY KEY,
    FullName VARCHAR(100) NOT NULL,
    Role VARCHAR(50),
    ContactNumber VARCHAR(20),
    Email VARCHAR(100),
    JoiningDate DATE
);

ALTER TABLE Staff ADD Password NVARCHAR(255);

INSERT INTO Staff (FullName, Role, ContactNumber, Email, JoiningDate) VALUES
('Ravi Patel', 'Manager', '9876543210', 'ravi.patel@example.com', '2023-01-15'),
('Sneha Shah', 'Receptionist', '9123456780', 'sneha.shah@example.com', '2024-03-10'),
('Amit Mehta', 'Housekeeping', '9012345678', 'amit.mehta@example.com', '2025-07-01');

-- Customers
INSERT INTO Customers (FullName, Gender, PhoneNumber, Email, Address) VALUES
('Ravi Patel', 'Male', '9876543210', 'ravi.patel@example.com', 'Ahmedabad, Gujarat'),
('Priya Mehta', 'Female', '9123456780', 'priya.mehta@example.com', 'Surat, Gujarat'),
('Amit Shah', 'Male', '9988776655', 'amit.shah@example.com', 'Vadodara, Gujarat');

-- RoomTypes
INSERT INTO RoomTypes (RoomTypeName) VALUES
('Deluxe'),
('Super Deluxe'),
('Suite');

-- Rooms
INSERT INTO Rooms (RoomNumber, RoomTypeID, Capacity, PricePerNight, IsAvaliable) VALUES
('A101', 1, 2, 2500.00, 1),
('A102', 2, 3, 3500.00, 1),
('A103', 3, 4, 5000.00, 1);

-- Bookings
INSERT INTO Bookings (CustomerId, RoomId, IDProofType, IDProofTypeNo, IDProofURL, CheckInDate, CheckOutDate, NumberOfGuests, NumberOfChildrens, TotalAmount, DiscountAmount, BookingStatus) VALUES
(1, 1, 'Aadhar', 'GJ1234567', 'https://example.com/id1', '2025-06-01', '2025-06-05', 2, 0, 10000.00, 500.00, 'Confirmed'),
(2, 2, 'Passport', 'X12345678', 'https://example.com/id2', '2025-06-10', '2025-06-12', 3, 1, 7000.00, 700.00, 'Pending'),
(3, 3, 'Driving License', 'DL567890', 'https://example.com/id3', '2025-06-15', '2025-06-20', 4, 2, 20000.00, 1000.00, 'Cancelled');

-- Payments
INSERT INTO Payments (BookingId, PaymentDate, AmountPaid, PaymentMode) VALUES
(1, '2025-06-01', 9500.00, 'Credit Card'),
(2, '2025-06-10', 6300.00, 'UPI'),
(3, '2025-06-15', 19000.00, 'Cash');



-- SQL Insert statements for 15 Gujarati people
INSERT INTO Customers (FullName, Gender, PhoneNumber, Email, Address)
VALUES
    ('Parth Patel', 'Male', '9876543210', 'parth.patel@gmail.com', '123 Gandhi Road, Ahmedabad, Gujarat'),
    ('Meera Shah', 'Female', '9876543211', 'meera.shah@gmail.com', '456 Nehru Street, Surat, Gujarat'),
    ('Raj Desai', 'Male', '9876543212', 'raj.desai@gmail.com', '789 Sardar Patel Road, Vadodara, Gujarat'),
    ('Priya Mehta', 'Female', '9876543213', 'priya.mehta@gmail.com', '101 MG Road, Rajkot, Gujarat'),
    ('Amit Joshi', 'Male', '9876543214', 'amit.joshi@gmail.com', '202 Ambedkar Avenue, Bhavnagar, Gujarat'),
    ('Neha Gandhi', 'Female', '9876543215', 'neha.gandhi@gmail.com', '303 Subhash Chandra Bose Lane, Jamnagar, Gujarat'),
    ('Vikram Modi', 'Male', '9876543216', 'vikram.modi@gmail.com', '404 Tagore Street, Gandhinagar, Gujarat'),
    ('Anjali Sharma', 'Female', '9876543217', 'anjali.sharma@gmail.com', '505 Vivekananda Road, Junagadh, Gujarat'),
    ('Karan Prajapati', 'Male', '9876543218', 'karan.prajapati@gmail.com', '606 Bhagat Singh Colony, Anand, Gujarat'),
    ('Pooja Trivedi', 'Female', '9876543219', 'pooja.trivedi@gmail.com', '707 Netaji Road, Nadiad, Gujarat'),
    ('Nikhil Bhatt', 'Male', '9876543220', 'nikhil.bhatt@gmail.com', '808 Tilak Nagar, Morbi, Gujarat'),
    ('Riya Vyas', 'Female', '9876543221', 'riya.vyas@gmail.com', '909 Shastri Street, Porbandar, Gujarat'),
    ('Sagar Parmar', 'Male', '9876543222', 'sagar.parmar@gmail.com', '1010 Azad Road, Veraval, Gujarat'),
    ('Divya Solanki', 'Female', '9876543223', 'divya.solanki@gmail.com', '1111 Bose Road, Godhra, Gujarat'),
    ('Jayesh Chauhan', 'Male', '9876543224', 'jayesh.chauhan@gmail.com', '1212 Gandhi Nagar, Bharuch, Gujarat');

	-- Insert data for RoomTypes
INSERT INTO RoomTypes (RoomTypeName) VALUES 
('Standard Single'),
('Standard Double'),
('Deluxe Single'),
('Deluxe Double'),
('Executive Suite'),
('Presidential Suite'),
('Family Room'),
('Connecting Room'),
('Accessible Room'),
('Ocean View'),
('Garden View'),
('Mountain View'),
('Penthouse'),
('Villa'),
('Cottage');

-- Insert data for Rooms (15 rooms with Gujarati-themed room numbers)
INSERT INTO Rooms (RoomNumber, RoomTypeId, Capacity, PricePerNight, IsAvaliable) VALUES
('GJ-101', 1, 1, 2500.00, 1),
('GJ-102', 2, 2, 3500.00, 1),
('GJ-103', 3, 1, 4000.00, 1),
('GJ-104', 4, 2, 5000.00, 1),
('GJ-105', 5, 2, 8000.00, 1),
('GJ-201', 6, 4, 15000.00, 1),
('GJ-202', 7, 4, 6000.00, 1),
('GJ-203', 8, 4, 7000.00, 1),
('GJ-204', 9, 2, 4500.00, 1),
('GJ-205', 10, 2, 6000.00, 1),
('GJ-301', 11, 2, 5500.00, 1),
('GJ-302', 12, 2, 5500.00, 1),
('GJ-303', 13, 4, 12000.00, 1),
('GJ-304', 14, 6, 18000.00, 1),
('GJ-305', 15, 3, 9000.00, 1);


-- Insert data for Staff (15 Gujarati staff members)
INSERT INTO Staff (FullName, Role, ContactNumber, Email, JoiningDate, Password) VALUES
('Priya Shah', 'Receptionist', '9876543211', 'priya.shah@hotel.com', '2022-02-20', 'password123'),
('Raj Mehta', 'Housekeeping', '9876543212', 'raj.mehta@hotel.com', '2022-03-10', 'password123'),
('Neha Gandhi', 'Chef', '9876543213', 'neha.gandhi@hotel.com', '2022-01-25', 'password123'),
('Vikram Joshi', 'Maintenance', '9876543214', 'vikram.joshi@hotel.com', '2022-04-05', 'password123'),
('Meera Desai', 'Receptionist', '9876543215', 'meera.desai@hotel.com', '2022-05-12', 'password123'),
('Karan Modi', 'Waiter', '9876543216', 'karan.modi@hotel.com', '2022-06-18', 'password123'),
('Anjali Trivedi', 'Housekeeping', '9876543217', 'anjali.trivedi@hotel.com', '2022-07-22', 'password123'),
('Nikhil Parikh', 'Security', '9876543218', 'nikhil.parikh@hotel.com', '2022-08-30', 'password123'),
('Pooja Bhatt', 'Spa Therapist', '9876543219', 'pooja.bhatt@hotel.com', '2022-09-15', 'password123'),
('Sanjay Vyas', 'Driver', '9876543220', 'sanjay.vyas@hotel.com', '2022-10-05', 'password123'),
('Divya Sharma', 'Event Coordinator', '9876543221', 'divya.sharma@hotel.com', '2022-11-10', 'password123'),
('Rahul Dave', 'IT Support', '9876543222', 'rahul.dave@hotel.com', '2022-12-01', 'password123'),
('Anita Prajapati', 'Accountant', '9876543223', 'anita.prajapati@hotel.com', '2023-01-15', 'password123'),
('Jayesh Thakkar', 'Concierge', '9876543224', 'jayesh.thakkar@hotel.com', '2023-02-20', 'password123');