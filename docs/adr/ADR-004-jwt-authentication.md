# ADR-004: Login with JWT

**Status:** Accepted

## Problem

A student may only see their own data, and you must be logged in to use the API.

## Decision

- After login the API gives a JWT token that is valid for 7 days.
- All endpoints need a token, except register and login.
- The user id always comes from the token, never from the request.
- Data of another student gives 404.
- Passwords are saved as a hash.
- The app saves the token in SecureStorage and removes it when you log out.

## Result

- Students cannot see each other's data. The integration tests check this.
- A token cannot be stopped before it expires.
