--
-- PostgreSQL database dump
--

\restrict tmRJ3v5cDUNPHt9tb5W8TZa8Yf7PP1EumMFXY7BO5XraO6b4oWMauVJU6NfUPBn

-- Dumped from database version 18.6
-- Dumped by pg_dump version 18.4

-- Started on 2026-12-14 03:33:19

SET statement_timeout = 0;
SET lock_timeout = 0;
SET idle_in_transaction_session_timeout = 0;
SET transaction_timeout = 0;
SET client_encoding = 'UTF8';
SET standard_conforming_strings = on;
SELECT pg_catalog.set_config('search_path', '', false);
SET check_function_bodies = false;
SET xmloption = content;
SET client_min_messages = warning;
SET row_security = off;

--
-- TOC entry 5087 (class 0 OID 44391)
-- Dependencies: 225
-- Data for Name: JobTitle; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public."JobTitle" ("Id", "Name") FROM stdin;
1	Системный администратор
2	Инженер техподдержки
3	Бухгалтер
4	Менеджер по продажам
\.


--
-- TOC entry 5089 (class 0 OID 44397)
-- Dependencies: 227
-- Data for Name: Subdivision; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public."Subdivision" ("Id", "Name") FROM stdin;
1	IT-отдел
2	Бухгалтерия
3	Отдел продаж
\.


--
-- TOC entry 5083 (class 0 OID 44377)
-- Dependencies: 221
-- Data for Name: Employees; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public."Employees" ("Id", "Surname", "Name", "Patronymic", "IdJobTitle", "IdSubdivision", "IsDeleted") FROM stdin;
1	Петров	Петя	Петрович	1	1	f
2	Лисицин	Павел	Викторович	2	2	f
\.


--
-- TOC entry 5085 (class 0 OID 44385)
-- Dependencies: 223
-- Data for Name: Equipment; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public."Equipment" ("Id", "Name", "IdSubdivision", "IsDeleted", "InventoryNumber") FROM stdin;
1	Лазерный станок	1	f	lazer1
2	Болгарка	3	f	bol1
\.


--
-- TOC entry 5094 (class 0 OID 44422)
-- Dependencies: 232
-- Data for Name: TicketsPriorities; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public."TicketsPriorities" ("Id", "Name") FROM stdin;
1	Low
2	Normal
3	High
4	Critical
\.


--
-- TOC entry 5096 (class 0 OID 44428)
-- Dependencies: 234
-- Data for Name: TicketsStatus; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public."TicketsStatus" ("Id", "Name") FROM stdin;
1	New
2	InProgress
3	Resolved
4	Closed
5	Cancelled
\.


--
-- TOC entry 5093 (class 0 OID 44411)
-- Dependencies: 231
-- Data for Name: Tickets; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public."Tickets" ("Id", "IdAuthor", "IdEquipment", "Heading", "Description", "IdPriority", "CreatedAt", "IdExecutor", "IdStatus") FROM stdin;
1	1	2	Ремонт оборудования	полный ремонт устаревшего оборудования	2	2026-12-13 00:00:00+05	2	1
4	1	1	замена лазера	лазер сломан	2	2026-12-14 00:38:27.755569+05	2	2
3	2	2	Заменить память в лазере	сломалась память	2	2026-12-14 00:35:09.877469+05	2	2
2	2	2	Заменить память в лазере	сломалась память	2	2026-12-14 00:34:49.074502+05	2	5
5	2	2	Глобальный ремонт		2	2026-12-14 01:11:56.802267+05	\N	1
\.


--
-- TOC entry 5081 (class 0 OID 44366)
-- Dependencies: 219
-- Data for Name: Comments; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public."Comments" ("Id", "IdTicket", "IdAuthor", "Content", "CreatedAt") FROM stdin;
\.


--
-- TOC entry 5091 (class 0 OID 44403)
-- Dependencies: 229
-- Data for Name: TicketStatusHistory; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public."TicketStatusHistory" ("Id", "IdTicket", "IdFromStatus", "IdToStatus", "ChangedAt", "IdChangedBy") FROM stdin;
3	1	1	2	2026-12-13 15:15:00+05	1
4	1	2	5	2026-12-13 15:20:00+05	1
5	1	1	3	2026-12-13 17:15:00+05	1
6	3	\N	1	2026-12-14 00:35:09.877469+05	2
10	4	\N	1	2026-12-14 00:38:27.755569+05	1
11	4	1	2	2026-12-14 00:38:52.729745+05	1
12	2	1	2	2026-12-14 00:39:00.441037+05	2
13	3	1	2	2026-12-14 00:39:05.226772+05	2
14	2	2	4	2026-12-14 01:05:43.998698+05	2
15	2	4	5	2026-12-14 01:05:48.232746+05	2
16	5	\N	1	2026-12-14 01:11:56.802267+05	2
\.


--
-- TOC entry 5104 (class 0 OID 0)
-- Dependencies: 220
-- Name: Comments_Id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public."Comments_Id_seq"', 1, false);


--
-- TOC entry 5105 (class 0 OID 0)
-- Dependencies: 222
-- Name: Employees_Id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public."Employees_Id_seq"', 2, true);


--
-- TOC entry 5106 (class 0 OID 0)
-- Dependencies: 224
-- Name: Equipment_Id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public."Equipment_Id_seq"', 2, true);


--
-- TOC entry 5107 (class 0 OID 0)
-- Dependencies: 226
-- Name: JobTitle_Id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public."JobTitle_Id_seq"', 4, true);


--
-- TOC entry 5108 (class 0 OID 0)
-- Dependencies: 228
-- Name: Subdivision_Id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public."Subdivision_Id_seq"', 3, true);


--
-- TOC entry 5109 (class 0 OID 0)
-- Dependencies: 230
-- Name: TicketStatusHistory_Id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public."TicketStatusHistory_Id_seq"', 16, true);


--
-- TOC entry 5110 (class 0 OID 0)
-- Dependencies: 233
-- Name: TicketsPriorities_Id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public."TicketsPriorities_Id_seq"', 4, true);


--
-- TOC entry 5111 (class 0 OID 0)
-- Dependencies: 235
-- Name: TicketsStatus_Id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public."TicketsStatus_Id_seq"', 5, true);


--
-- TOC entry 5112 (class 0 OID 0)
-- Dependencies: 236
-- Name: Tickets_Id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public."Tickets_Id_seq"', 5, true);


-- Completed on 2026-12-14 03:33:20

--
-- PostgreSQL database dump complete
--

\unrestrict tmRJ3v5cDUNPHt9tb5W8TZa8Yf7PP1EumMFXY7BO5XraO6b4oWMauVJU6NfUPBn

