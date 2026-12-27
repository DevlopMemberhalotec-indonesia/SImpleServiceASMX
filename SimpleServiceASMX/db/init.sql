create table if not exists devices (
	id varchar(50) primary key,
	type     varchar(100) NOT NULL,
    name     varchar(200) NOT NULL,
    protocol varchar(50)  NOT NULL,
    status   varchar(50)  NOT NULL 
);

INSERT INTO devices (id, type, name, protocol, status) VALUES
('DEV001', 'gateway',            'Raspberry Pi 4',  'MQTT', 'active'),
('DEV002', 'industrial-gateway', 'Siemens IOT2050', 'MQTT', 'active')
ON CONFLICT (id) DO NOTHING;