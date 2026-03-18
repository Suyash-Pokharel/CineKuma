-- Migration: Fix FK on TICKETS.BOOKING_ID to reference USERS.USER_ID
-- Run with SQL*Plus or SQL Developer as a user with ALTER TABLE privileges.
-- This script is idempotent: it checks USER_CONSTRAINTS before dropping/creating.

SET SERVEROUTPUT ON

DECLARE
  v_cnt NUMBER := 0;
BEGIN
  -- Drop old FK_TICKET_BOOKING if it exists (legacy constraint name)
  SELECT COUNT(*)
  INTO v_cnt
  FROM USER_CONSTRAINTS
  WHERE TABLE_NAME = 'TICKETS'
    AND CONSTRAINT_NAME = 'FK_TICKET_BOOKING';

  IF v_cnt > 0 THEN
    EXECUTE IMMEDIATE 'ALTER TABLE TICKETS DROP CONSTRAINT FK_TICKET_BOOKING';
    DBMS_OUTPUT.PUT_LINE('Dropped old constraint FK_TICKET_BOOKING on TICKETS');
  ELSE
    DBMS_OUTPUT.PUT_LINE('Constraint FK_TICKET_BOOKING does not exist on TICKETS; nothing to drop');
  END IF;

  -- Ensure FK from TICKETS.BOOKING_ID to USERS.USER_ID exists
  SELECT COUNT(*)
  INTO v_cnt
  FROM USER_CONSTRAINTS
  WHERE TABLE_NAME = 'TICKETS'
    AND CONSTRAINT_NAME = 'FK_TICKETS_USER';

  IF v_cnt = 0 THEN
    EXECUTE IMMEDIATE 'ALTER TABLE TICKETS ADD CONSTRAINT FK_TICKETS_USER FOREIGN KEY (BOOKING_ID) REFERENCES USERS(USER_ID)';
    DBMS_OUTPUT.PUT_LINE('Created constraint FK_TICKETS_USER (TICKETS.BOOKING_ID -> USERS.USER_ID)');
  ELSE
    DBMS_OUTPUT.PUT_LINE('Constraint FK_TICKETS_USER already exists; no change needed');
  END IF;

EXCEPTION
  WHEN OTHERS THEN
    DBMS_OUTPUT.PUT_LINE('Migration error in fix_ticket_booking_fk.sql: ' || SQLERRM);
END;
/

-- End of migration
