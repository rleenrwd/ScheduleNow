-- Run once against a newly initialized, empty database only.
USE client_schedule;
SET time_zone = '+00:00';
START TRANSACTION;
SET @now = UTC_TIMESTAMP();
INSERT INTO country (countryId,country,createDate,createdBy,lastUpdate,lastUpdateBy) VALUES
(1,'US',@now,'seed',@now,'seed'),(2,'UK',@now,'seed',@now,'seed');
INSERT INTO city (cityId,city,countryId,createDate,createdBy,lastUpdate,lastUpdateBy) VALUES
(1,'Phoenix',1,@now,'seed',@now,'seed'),(2,'New York',1,@now,'seed',@now,'seed'),(3,'London',2,@now,'seed',@now,'seed');
INSERT INTO address (addressId,address,address2,cityId,postalCode,phone,createDate,createdBy,lastUpdate,lastUpdateBy) VALUES
(1,'100 Example Street','',1,'85001','602-555-0101',@now,'seed',@now,'seed'),
(2,'200 Example Avenue','',2,'10001','212-555-0102',@now,'seed',@now,'seed'),
(3,'300 Example Road','',3,'SW1A 1AA','020-7946-0958',@now,'seed',@now,'seed');
INSERT INTO customer (customerId,customerName,addressId,active,createDate,createdBy,lastUpdate,lastUpdateBy) VALUES
(1,'Alex Morgan',1,1,@now,'seed',@now,'seed'),(2,'Jordan Ellis',2,1,@now,'seed',@now,'seed'),(3,'Taylor Reed',3,1,@now,'seed',@now,'seed');
-- Demonstration account only; legacy application uses plaintext passwords.
INSERT INTO `user` (userId,userName,password,active,createDate,createdBy,lastUpdate,lastUpdateBy) VALUES
(1,'test','test',1,@now,'seed',@now,'seed');
-- Next Monday (UTC), at hours valid in Eastern Time year-round.
SET @monday = DATE_ADD(UTC_DATE(), INTERVAL (7 - WEEKDAY(UTC_DATE())) DAY);
INSERT INTO appointment (appointmentId,customerId,userId,title,description,location,contact,type,url,`start`,`end`,createDate,createdBy,lastUpdate,lastUpdateBy) VALUES
(1,1,1,'Initial consultation','Demo appointment','Remote','Alex Morgan','Consultation','',TIMESTAMP(@monday,'15:00:00'),TIMESTAMP(@monday,'16:00:00'),@now,'seed',@now,'seed'),
(2,2,1,'Project review','Demo appointment','Remote','Jordan Ellis','Review','',TIMESTAMP(@monday,'17:00:00'),TIMESTAMP(@monday,'18:00:00'),@now,'seed',@now,'seed'),
(3,3,1,'Planning session','Demo appointment','Remote','Taylor Reed','Consultation','',TIMESTAMP(DATE_ADD(@monday, INTERVAL 1 DAY),'15:00:00'),TIMESTAMP(DATE_ADD(@monday, INTERVAL 1 DAY),'16:00:00'),@now,'seed',@now,'seed');
COMMIT;
