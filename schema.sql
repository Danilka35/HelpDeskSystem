--
-- PostgreSQL database dump
--

\restrict Dvvm3PNSQDKugVRQac6gMp2QTjmK55QlNIbTGq95wZR9wNgbhWfecsWZQzDPsCh

-- Dumped from database version 18.6
-- Dumped by pg_dump version 18.4

-- Started on 2026-12-14 03:32:51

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

SET default_tablespace = '';

SET default_table_access_method = heap;

--
-- TOC entry 219 (class 1259 OID 44366)
-- Name: Comments; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public."Comments" (
    "Id" integer NOT NULL,
    "IdTicket" integer NOT NULL,
    "IdAuthor" integer NOT NULL,
    "Content" text NOT NULL,
    "CreatedAt" timestamp with time zone NOT NULL
);


ALTER TABLE public."Comments" OWNER TO postgres;

--
-- TOC entry 220 (class 1259 OID 44376)
-- Name: Comments_Id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."Comments_Id_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."Comments_Id_seq" OWNER TO postgres;

--
-- TOC entry 5100 (class 0 OID 0)
-- Dependencies: 220
-- Name: Comments_Id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."Comments_Id_seq" OWNED BY public."Comments"."Id";


--
-- TOC entry 221 (class 1259 OID 44377)
-- Name: Employees; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public."Employees" (
    "Id" integer NOT NULL,
    "Surname" character varying(50) NOT NULL,
    "Name" character varying(50) NOT NULL,
    "Patronymic" character varying(50),
    "IdJobTitle" integer NOT NULL,
    "IdSubdivision" integer,
    "IsDeleted" boolean DEFAULT false NOT NULL
);


ALTER TABLE public."Employees" OWNER TO postgres;

--
-- TOC entry 222 (class 1259 OID 44384)
-- Name: Employees_Id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."Employees_Id_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."Employees_Id_seq" OWNER TO postgres;

--
-- TOC entry 5101 (class 0 OID 0)
-- Dependencies: 222
-- Name: Employees_Id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."Employees_Id_seq" OWNED BY public."Employees"."Id";


--
-- TOC entry 223 (class 1259 OID 44385)
-- Name: Equipment; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public."Equipment" (
    "Id" integer NOT NULL,
    "Name" character varying(150) NOT NULL,
    "IdSubdivision" integer,
    "IsDeleted" boolean DEFAULT false,
    "InventoryNumber" character varying(50) NOT NULL
);


ALTER TABLE public."Equipment" OWNER TO postgres;

--
-- TOC entry 224 (class 1259 OID 44390)
-- Name: Equipment_Id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."Equipment_Id_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."Equipment_Id_seq" OWNER TO postgres;

--
-- TOC entry 5102 (class 0 OID 0)
-- Dependencies: 224
-- Name: Equipment_Id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."Equipment_Id_seq" OWNED BY public."Equipment"."Id";


--
-- TOC entry 225 (class 1259 OID 44391)
-- Name: JobTitle; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public."JobTitle" (
    "Id" integer NOT NULL,
    "Name" character varying(50) NOT NULL
);


ALTER TABLE public."JobTitle" OWNER TO postgres;

--
-- TOC entry 226 (class 1259 OID 44396)
-- Name: JobTitle_Id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."JobTitle_Id_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."JobTitle_Id_seq" OWNER TO postgres;

--
-- TOC entry 5103 (class 0 OID 0)
-- Dependencies: 226
-- Name: JobTitle_Id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."JobTitle_Id_seq" OWNED BY public."JobTitle"."Id";


--
-- TOC entry 227 (class 1259 OID 44397)
-- Name: Subdivision; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public."Subdivision" (
    "Id" integer NOT NULL,
    "Name" character varying(50) NOT NULL
);


ALTER TABLE public."Subdivision" OWNER TO postgres;

--
-- TOC entry 228 (class 1259 OID 44402)
-- Name: Subdivision_Id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."Subdivision_Id_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."Subdivision_Id_seq" OWNER TO postgres;

--
-- TOC entry 5104 (class 0 OID 0)
-- Dependencies: 228
-- Name: Subdivision_Id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."Subdivision_Id_seq" OWNED BY public."Subdivision"."Id";


--
-- TOC entry 229 (class 1259 OID 44403)
-- Name: TicketStatusHistory; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public."TicketStatusHistory" (
    "Id" integer NOT NULL,
    "IdTicket" integer NOT NULL,
    "IdFromStatus" integer,
    "IdToStatus" integer NOT NULL,
    "ChangedAt" timestamp with time zone NOT NULL,
    "IdChangedBy" integer
);


ALTER TABLE public."TicketStatusHistory" OWNER TO postgres;

--
-- TOC entry 230 (class 1259 OID 44410)
-- Name: TicketStatusHistory_Id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."TicketStatusHistory_Id_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."TicketStatusHistory_Id_seq" OWNER TO postgres;

--
-- TOC entry 5105 (class 0 OID 0)
-- Dependencies: 230
-- Name: TicketStatusHistory_Id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."TicketStatusHistory_Id_seq" OWNED BY public."TicketStatusHistory"."Id";


--
-- TOC entry 231 (class 1259 OID 44411)
-- Name: Tickets; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public."Tickets" (
    "Id" integer NOT NULL,
    "IdAuthor" integer NOT NULL,
    "IdEquipment" integer NOT NULL,
    "Heading" character varying(200) NOT NULL,
    "Description" character varying(2000),
    "IdPriority" integer NOT NULL,
    "CreatedAt" timestamp with time zone NOT NULL,
    "IdExecutor" integer,
    "IdStatus" integer DEFAULT 1 NOT NULL,
    CONSTRAINT chk_tickets_desc_length CHECK ((length(("Description")::text) <= 2000)),
    CONSTRAINT chk_tickets_heading_not_empty CHECK ((TRIM(BOTH FROM "Heading") <> ''::text))
);


ALTER TABLE public."Tickets" OWNER TO postgres;

--
-- TOC entry 232 (class 1259 OID 44422)
-- Name: TicketsPriorities; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public."TicketsPriorities" (
    "Id" integer NOT NULL,
    "Name" character varying(50) NOT NULL
);


ALTER TABLE public."TicketsPriorities" OWNER TO postgres;

--
-- TOC entry 233 (class 1259 OID 44427)
-- Name: TicketsPriorities_Id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."TicketsPriorities_Id_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."TicketsPriorities_Id_seq" OWNER TO postgres;

--
-- TOC entry 5106 (class 0 OID 0)
-- Dependencies: 233
-- Name: TicketsPriorities_Id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."TicketsPriorities_Id_seq" OWNED BY public."TicketsPriorities"."Id";


--
-- TOC entry 234 (class 1259 OID 44428)
-- Name: TicketsStatus; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public."TicketsStatus" (
    "Id" integer NOT NULL,
    "Name" character varying(50) NOT NULL
);


ALTER TABLE public."TicketsStatus" OWNER TO postgres;

--
-- TOC entry 235 (class 1259 OID 44433)
-- Name: TicketsStatus_Id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."TicketsStatus_Id_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."TicketsStatus_Id_seq" OWNER TO postgres;

--
-- TOC entry 5107 (class 0 OID 0)
-- Dependencies: 235
-- Name: TicketsStatus_Id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."TicketsStatus_Id_seq" OWNED BY public."TicketsStatus"."Id";


--
-- TOC entry 236 (class 1259 OID 44434)
-- Name: Tickets_Id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."Tickets_Id_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."Tickets_Id_seq" OWNER TO postgres;

--
-- TOC entry 5108 (class 0 OID 0)
-- Dependencies: 236
-- Name: Tickets_Id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."Tickets_Id_seq" OWNED BY public."Tickets"."Id";


--
-- TOC entry 4896 (class 2604 OID 44435)
-- Name: Comments Id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Comments" ALTER COLUMN "Id" SET DEFAULT nextval('public."Comments_Id_seq"'::regclass);


--
-- TOC entry 4897 (class 2604 OID 44436)
-- Name: Employees Id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Employees" ALTER COLUMN "Id" SET DEFAULT nextval('public."Employees_Id_seq"'::regclass);


--
-- TOC entry 4899 (class 2604 OID 44437)
-- Name: Equipment Id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Equipment" ALTER COLUMN "Id" SET DEFAULT nextval('public."Equipment_Id_seq"'::regclass);


--
-- TOC entry 4901 (class 2604 OID 44438)
-- Name: JobTitle Id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."JobTitle" ALTER COLUMN "Id" SET DEFAULT nextval('public."JobTitle_Id_seq"'::regclass);


--
-- TOC entry 4902 (class 2604 OID 44439)
-- Name: Subdivision Id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Subdivision" ALTER COLUMN "Id" SET DEFAULT nextval('public."Subdivision_Id_seq"'::regclass);


--
-- TOC entry 4903 (class 2604 OID 44440)
-- Name: TicketStatusHistory Id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."TicketStatusHistory" ALTER COLUMN "Id" SET DEFAULT nextval('public."TicketStatusHistory_Id_seq"'::regclass);


--
-- TOC entry 4904 (class 2604 OID 44441)
-- Name: Tickets Id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Tickets" ALTER COLUMN "Id" SET DEFAULT nextval('public."Tickets_Id_seq"'::regclass);


--
-- TOC entry 4906 (class 2604 OID 44442)
-- Name: TicketsPriorities Id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."TicketsPriorities" ALTER COLUMN "Id" SET DEFAULT nextval('public."TicketsPriorities_Id_seq"'::regclass);


--
-- TOC entry 4907 (class 2604 OID 44443)
-- Name: TicketsStatus Id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."TicketsStatus" ALTER COLUMN "Id" SET DEFAULT nextval('public."TicketsStatus_Id_seq"'::regclass);


--
-- TOC entry 4911 (class 2606 OID 44445)
-- Name: Comments Comments_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Comments"
    ADD CONSTRAINT "Comments_pkey" PRIMARY KEY ("Id");


--
-- TOC entry 4913 (class 2606 OID 44447)
-- Name: Employees Employees_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Employees"
    ADD CONSTRAINT "Employees_pkey" PRIMARY KEY ("Id");


--
-- TOC entry 4915 (class 2606 OID 44542)
-- Name: Equipment Equipment_InventoryNumber_key; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Equipment"
    ADD CONSTRAINT "Equipment_InventoryNumber_key" UNIQUE ("InventoryNumber");


--
-- TOC entry 4917 (class 2606 OID 44449)
-- Name: Equipment Equipment_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Equipment"
    ADD CONSTRAINT "Equipment_pkey" PRIMARY KEY ("Id");


--
-- TOC entry 4919 (class 2606 OID 44451)
-- Name: JobTitle JobTitle_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."JobTitle"
    ADD CONSTRAINT "JobTitle_pkey" PRIMARY KEY ("Id");


--
-- TOC entry 4921 (class 2606 OID 44453)
-- Name: Subdivision Subdivision_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Subdivision"
    ADD CONSTRAINT "Subdivision_pkey" PRIMARY KEY ("Id");


--
-- TOC entry 4923 (class 2606 OID 44455)
-- Name: TicketStatusHistory TicketStatusHistory_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."TicketStatusHistory"
    ADD CONSTRAINT "TicketStatusHistory_pkey" PRIMARY KEY ("Id");


--
-- TOC entry 4931 (class 2606 OID 44457)
-- Name: TicketsPriorities TicketsPriorities_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."TicketsPriorities"
    ADD CONSTRAINT "TicketsPriorities_pkey" PRIMARY KEY ("Id");


--
-- TOC entry 4933 (class 2606 OID 44459)
-- Name: TicketsStatus TicketsStatus_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."TicketsStatus"
    ADD CONSTRAINT "TicketsStatus_pkey" PRIMARY KEY ("Id");


--
-- TOC entry 4925 (class 2606 OID 44461)
-- Name: Tickets Tickets_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Tickets"
    ADD CONSTRAINT "Tickets_pkey" PRIMARY KEY ("Id");


--
-- TOC entry 4926 (class 1259 OID 44549)
-- Name: idx_tickets_created_at; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_tickets_created_at ON public."Tickets" USING btree ("CreatedAt");


--
-- TOC entry 4927 (class 1259 OID 44550)
-- Name: idx_tickets_executor; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_tickets_executor ON public."Tickets" USING btree ("IdExecutor");


--
-- TOC entry 4928 (class 1259 OID 44548)
-- Name: idx_tickets_priority; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_tickets_priority ON public."Tickets" USING btree ("IdPriority");


--
-- TOC entry 4929 (class 1259 OID 44547)
-- Name: idx_tickets_status; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_tickets_status ON public."Tickets" USING btree ("IdStatus");


--
-- TOC entry 4934 (class 2606 OID 44462)
-- Name: Comments Comments_IdAuthor_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Comments"
    ADD CONSTRAINT "Comments_IdAuthor_fkey" FOREIGN KEY ("IdAuthor") REFERENCES public."Employees"("Id") NOT VALID;


--
-- TOC entry 4935 (class 2606 OID 44467)
-- Name: Comments Comments_IdTicket_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Comments"
    ADD CONSTRAINT "Comments_IdTicket_fkey" FOREIGN KEY ("IdTicket") REFERENCES public."Tickets"("Id") NOT VALID;


--
-- TOC entry 4936 (class 2606 OID 44472)
-- Name: Employees Employees_IdJobTitle_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Employees"
    ADD CONSTRAINT "Employees_IdJobTitle_fkey" FOREIGN KEY ("IdJobTitle") REFERENCES public."JobTitle"("Id") NOT VALID;


--
-- TOC entry 4937 (class 2606 OID 44477)
-- Name: Employees Employees_IdSubdivision_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Employees"
    ADD CONSTRAINT "Employees_IdSubdivision_fkey" FOREIGN KEY ("IdSubdivision") REFERENCES public."Subdivision"("Id") NOT VALID;


--
-- TOC entry 4938 (class 2606 OID 44482)
-- Name: Equipment Equipment_IdSubdivision_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Equipment"
    ADD CONSTRAINT "Equipment_IdSubdivision_fkey" FOREIGN KEY ("IdSubdivision") REFERENCES public."Subdivision"("Id") NOT VALID;


--
-- TOC entry 4939 (class 2606 OID 44487)
-- Name: TicketStatusHistory TicketStatusHistory_IdChangedBy_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."TicketStatusHistory"
    ADD CONSTRAINT "TicketStatusHistory_IdChangedBy_fkey" FOREIGN KEY ("IdChangedBy") REFERENCES public."Employees"("Id") NOT VALID;


--
-- TOC entry 4940 (class 2606 OID 44492)
-- Name: TicketStatusHistory TicketStatusHistory_IdFromStatus_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."TicketStatusHistory"
    ADD CONSTRAINT "TicketStatusHistory_IdFromStatus_fkey" FOREIGN KEY ("IdFromStatus") REFERENCES public."TicketsStatus"("Id") NOT VALID;


--
-- TOC entry 4941 (class 2606 OID 44497)
-- Name: TicketStatusHistory TicketStatusHistory_IdTicket_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."TicketStatusHistory"
    ADD CONSTRAINT "TicketStatusHistory_IdTicket_fkey" FOREIGN KEY ("IdTicket") REFERENCES public."Tickets"("Id") NOT VALID;


--
-- TOC entry 4942 (class 2606 OID 44502)
-- Name: TicketStatusHistory TicketStatusHistory_IdToStatus_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."TicketStatusHistory"
    ADD CONSTRAINT "TicketStatusHistory_IdToStatus_fkey" FOREIGN KEY ("IdToStatus") REFERENCES public."TicketsStatus"("Id") NOT VALID;


--
-- TOC entry 4943 (class 2606 OID 44507)
-- Name: Tickets Tickets_IdAuthor_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Tickets"
    ADD CONSTRAINT "Tickets_IdAuthor_fkey" FOREIGN KEY ("IdAuthor") REFERENCES public."Employees"("Id") NOT VALID;


--
-- TOC entry 4944 (class 2606 OID 44512)
-- Name: Tickets Tickets_IdEquipment_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Tickets"
    ADD CONSTRAINT "Tickets_IdEquipment_fkey" FOREIGN KEY ("IdEquipment") REFERENCES public."Equipment"("Id") NOT VALID;


--
-- TOC entry 4945 (class 2606 OID 44517)
-- Name: Tickets Tickets_IdExecutor_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Tickets"
    ADD CONSTRAINT "Tickets_IdExecutor_fkey" FOREIGN KEY ("IdExecutor") REFERENCES public."Employees"("Id") NOT VALID;


--
-- TOC entry 4946 (class 2606 OID 44522)
-- Name: Tickets Tickets_IdPriority_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Tickets"
    ADD CONSTRAINT "Tickets_IdPriority_fkey" FOREIGN KEY ("IdPriority") REFERENCES public."TicketsPriorities"("Id") NOT VALID;


--
-- TOC entry 4947 (class 2606 OID 44530)
-- Name: Tickets Tickets_IdStatus_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Tickets"
    ADD CONSTRAINT "Tickets_IdStatus_fkey" FOREIGN KEY ("IdStatus") REFERENCES public."TicketsStatus"("Id");


-- Completed on 2026-12-14 03:32:52

--
-- PostgreSQL database dump complete
--

\unrestrict Dvvm3PNSQDKugVRQac6gMp2QTjmK55QlNIbTGq95wZR9wNgbhWfecsWZQzDPsCh

