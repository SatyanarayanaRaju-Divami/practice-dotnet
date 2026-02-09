# Capstone API Testing Guide

This document provides comprehensive information about all available APIs with test payloads.

## Base URL
```
http://localhost:5073
```

## Swagger UI
```
http://localhost:5073/swagger
```

---

## 1. Authentication APIs

### 1.1 Register User
**Endpoint:** `POST /api/auth/register`  
**Description:** Register a new user  
**Authentication:** Not required

**Request Body:**
```json
{
  "name": "John Doe",
  "email": "john.doe@example.com",
  "password": "SecurePass123"
}
```

**Response (Success):**
```json
{
  "traceId": "guid-here",
  "data": {
    "token": "jwt-token-here",
    "email": "john.doe@example.com",
    "role": "User",
    "name": "John Doe"
  }
}
```

**cURL Example:**
```bash
curl -X POST http://localhost:5073/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "name": "John Doe",
    "email": "john.doe@example.com",
    "password": "SecurePass123"
  }'
```

---

### 1.2 Register Admin
**Endpoint:** `POST /api/auth/admin/register`  
**Description:** Register a new admin user  
**Authentication:** Not required

**Request Body:**
```json
{
  "name": "Admin User",
  "email": "admin@example.com",
  "password": "AdminPass123"
}
```

**Response (Success):**
```json
{
  "traceId": "guid-here",
  "data": {
    "token": "jwt-token-here",
    "email": "admin@example.com",
    "role": "Admin",
    "name": "Admin User"
  }
}
```

**cURL Example:**
```bash
curl -X POST http://localhost:5073/api/auth/admin/register \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Admin User",
    "email": "admin@example.com",
    "password": "AdminPass123"
  }'
```

---

### 1.3 Login
**Endpoint:** `POST /api/auth/login`  
**Description:** Login with email and password  
**Authentication:** Not required

**Request Body:**
```json
{
  "email": "john.doe@example.com",
  "password": "SecurePass123"
}
```

**Response (Success):**
```json
{
  "traceId": "guid-here",
  "data": {
    "token": "jwt-token-here",
    "email": "john.doe@example.com",
    "role": "User",
    "name": "John Doe"
  }
}
```

**cURL Example:**
```bash
curl -X POST http://localhost:5073/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "john.doe@example.com",
    "password": "SecurePass123"
  }'
```

---

## 2. Policy APIs (Public)

### 2.1 Get All Policies
**Endpoint:** `GET /api/policies/policy`  
**Description:** Get all available policies  
**Authentication:** Not required

**Response (Success):**
```json
{
  "traceId": "guid-here",
  "data": [
    {
      "id": 1,
      "policyName": "Health Insurance",
      "description": "Comprehensive health coverage",
      "premiumAmount": 5000,
      "isActive": true,
      "createdAt": "2024-01-01T00:00:00",
      "updatedAt": "2024-01-01T00:00:00"
    }
  ]
}
```

**cURL Example:**
```bash
curl -X GET http://localhost:5073/api/policies/policy
```

---

### 2.2 Get Policy by ID
**Endpoint:** `GET /api/policies/policy/{id}`  
**Description:** Get a specific policy by ID  
**Authentication:** Not required

**cURL Example:**
```bash
curl -X GET http://localhost:5073/api/policies/policy/1
```

**Response (Success):**
```json
{
  "traceId": "guid-here",
  "data": {
    "id": 1,
    "policyName": "Health Insurance",
    "description": "Comprehensive health coverage",
    "premiumAmount": 5000,
    "isActive": true,
    "createdAt": "2024-01-01T00:00:00",
    "updatedAt": "2024-01-01T00:00:00"
  }
}
```

---

### 2.3 Search Policies by Amount
**Endpoint:** `GET /api/policies/searchPolicies?minAmount={min}&maxAmount={max}`  
**Description:** Search policies within a premium amount range  
**Authentication:** Not required

**Query Parameters:**
- `minAmount`: Minimum premium amount (decimal)
- `maxAmount`: Maximum premium amount (decimal)

**cURL Example:**
```bash
curl -X GET "http://localhost:5073/api/policies/searchPolicies?minAmount=1000&maxAmount=10000"
```

**Response (Success):**
```json
{
  "traceId": "guid-here",
  "data": [
    {
      "id": 1,
      "policyName": "Health Insurance",
      "description": "Comprehensive health coverage",
      "premiumAmount": 5000,
      "isActive": true,
      "createdAt": "2024-01-01T00:00:00",
      "updatedAt": "2024-01-01T00:00:00"
    }
  ]
}
```

---

### 2.4 Get Policies by Status
**Endpoint:** `GET /api/policies/policyByStatus?isActive={status}`  
**Description:** Get policies filtered by active/inactive status  
**Authentication:** Not required

**Query Parameters:**
- `isActive`: "true" or "false"

**cURL Example:**
```bash
curl -X GET "http://localhost:5073/api/policies/policyByStatus?isActive=true"
```

**Response (Success):**
```json
{
  "traceId": "guid-here",
  "data": [
    {
      "id": 1,
      "policyName": "Health Insurance",
      "description": "Comprehensive health coverage",
      "premiumAmount": 5000,
      "isActive": true,
      "createdAt": "2024-01-01T00:00:00",
      "updatedAt": "2024-01-01T00:00:00"
    }
  ]
}
```

---

## 3. Enrollment APIs (Authenticated Users)

### 3.1 Enroll in Policy
**Endpoint:** `POST /api/policies/{policyId}/enroll`  
**Description:** Enroll the authenticated user in a policy  
**Authentication:** Required (Bearer Token)

**cURL Example:**
```bash
curl -X POST http://localhost:5073/api/policies/1/enroll \
  -H "Authorization: Bearer YOUR_JWT_TOKEN_HERE"
```

**Response (Success):**
```json
{
  "traceId": "guid-here",
  "data": {
    "enrollmentId": 1,
    "policyId": 1,
    "status": "Pending",
    "enrolledAt": "2024-01-01T10:00:00",
    "message": "Enrollment request submitted successfully"
  }
}
```

---

### 3.2 Get My Enrollments
**Endpoint:** `GET /api/my/enrollments`  
**Description:** Get all enrollments for the authenticated user  
**Authentication:** Required (Bearer Token)

**cURL Example:**
```bash
curl -X GET http://localhost:5073/api/my/enrollments \
  -H "Authorization: Bearer YOUR_JWT_TOKEN_HERE"
```

**Response (Success):**
```json
{
  "traceId": "guid-here",
  "data": [
    {
      "enrollmentId": 1,
      "policyId": 1,
      "policyName": "Health Insurance",
      "premiumAmount": 5000,
      "status": "Pending",
      "enrolledAt": "2024-01-01T10:00:00",
      "reviewedAt": null
    }
  ]
}
```

---

## 4. Admin Policy APIs (Admin Only)

### 4.1 Create Policy
**Endpoint:** `POST /api/admin/policies`  
**Description:** Create a new policy  
**Authentication:** Required (Admin Role)

**Request Body:**
```json
{
  "policyName": "Life Insurance",
  "description": "Comprehensive life coverage",
  "premiumAmount": 8000,
  "isActive": true
}
```

**cURL Example:**
```bash
curl -X POST http://localhost:5073/api/admin/policies \
  -H "Authorization: Bearer YOUR_ADMIN_JWT_TOKEN_HERE" \
  -H "Content-Type: application/json" \
  -d '{
    "policyName": "Life Insurance",
    "description": "Comprehensive life coverage",
    "premiumAmount": 8000,
    "isActive": true
  }'
```

**Response (Success):**
```json
{
  "traceId": "guid-here",
  "data": {
    "id": 2,
    "policyName": "Life Insurance",
    "description": "Comprehensive life coverage",
    "premiumAmount": 8000,
    "isActive": true,
    "createdAt": "2024-01-01T00:00:00",
    "updatedAt": "2024-01-01T00:00:00"
  }
}
```

---

### 4.2 Update Policy
**Endpoint:** `PUT /api/admin/policies/{id}`  
**Description:** Update an existing policy  
**Authentication:** Required (Admin Role)

**Request Body:**
```json
{
  "id": 1,
  "policyName": "Updated Health Insurance",
  "description": "Updated comprehensive health coverage",
  "premiumAmount": 5500,
  "isActive": true
}
```

**cURL Example:**
```bash
curl -X PUT http://localhost:5073/api/admin/policies/1 \
  -H "Authorization: Bearer YOUR_ADMIN_JWT_TOKEN_HERE" \
  -H "Content-Type: application/json" \
  -d '{
    "id": 1,
    "policyName": "Updated Health Insurance",
    "description": "Updated comprehensive health coverage",
    "premiumAmount": 5500,
    "isActive": true
  }'
```

**Response (Success):**
```json
{
  "traceId": "guid-here",
  "data": {
    "id": 1,
    "policyName": "Updated Health Insurance",
    "description": "Updated comprehensive health coverage",
    "premiumAmount": 5500,
    "isActive": true,
    "createdAt": "2024-01-01T00:00:00",
    "updatedAt": "2024-01-02T00:00:00"
  }
}
```

---

### 4.3 Update Policy Status
**Endpoint:** `PATCH /api/admin/policies/{id}/status`  
**Description:** Activate or deactivate a policy  
**Authentication:** Required (Admin Role)

**Request Body:**
```json
{
  "isActive": false
}
```

**cURL Example:**
```bash
curl -X PATCH http://localhost:5073/api/admin/policies/1/status \
  -H "Authorization: Bearer YOUR_ADMIN_JWT_TOKEN_HERE" \
  -H "Content-Type: application/json" \
  -d '{
    "isActive": false
  }'
```

**Response (Success):**
```json
{
  "traceId": "guid-here",
  "data": {
    "id": 1,
    "policyName": "Health Insurance",
    "description": "Comprehensive health coverage",
    "premiumAmount": 5000,
    "isActive": false,
    "createdAt": "2024-01-01T00:00:00",
    "updatedAt": "2024-01-03T00:00:00"
  }
}
```

---

## 5. Admin Enrollment APIs (Admin Only)

### 5.1 Get Enrollments by Status
**Endpoint:** `GET /api/admin/enrollments?status={status}`  
**Description:** Get all enrollments filtered by status  
**Authentication:** Required (Admin Role)

**Query Parameters:**
- `status`: "Pending" (default), "Approved", or "Rejected"

**cURL Example:**
```bash
curl -X GET "http://localhost:5073/api/admin/enrollments?status=Pending" \
  -H "Authorization: Bearer YOUR_ADMIN_JWT_TOKEN_HERE"
```

**Response (Success):**
```json
{
  "traceId": "guid-here",
  "data": [
    {
      "enrollmentId": 1,
      "userId": 2,
      "userName": "John Doe",
      "userEmail": "john.doe@example.com",
      "policyId": 1,
      "policyName": "Health Insurance",
      "premiumAmount": 5000,
      "status": "Pending",
      "enrolledAt": "2024-01-01T10:00:00",
      "reviewedAt": null
    }
  ]
}
```

---

### 5.2 Approve Enrollment
**Endpoint:** `POST /api/admin/enrollments/{id}/approve`  
**Description:** Approve a pending enrollment  
**Authentication:** Required (Admin Role)

**cURL Example:**
```bash
curl -X POST http://localhost:5073/api/admin/enrollments/1/approve \
  -H "Authorization: Bearer YOUR_ADMIN_JWT_TOKEN_HERE"
```

**Response (Success):**
```json
{
  "traceId": "guid-here",
  "data": {
    "enrollmentId": 1,
    "userId": 2,
    "policyId": 1,
    "status": "Approved",
    "reviewedAt": "2024-01-02T10:00:00",
    "message": "Enrollment approved successfully"
  }
}
```

---

### 5.3 Reject Enrollment
**Endpoint:** `POST /api/admin/enrollments/{id}/reject`  
**Description:** Reject a pending enrollment  
**Authentication:** Required (Admin Role)

**cURL Example:**
```bash
curl -X POST http://localhost:5073/api/admin/enrollments/1/reject \
  -H "Authorization: Bearer YOUR_ADMIN_JWT_TOKEN_HERE"
```

**Response (Success):**
```json
{
  "traceId": "guid-here",
  "data": {
    "enrollmentId": 1,
    "userId": 2,
    "policyId": 1,
    "status": "Rejected",
    "reviewedAt": "2024-01-02T10:00:00",
    "message": "Enrollment rejected successfully"
  }
}
```

---

## 6. Complete Testing Workflow

### Step 1: Register Admin User
```bash
curl -X POST http://localhost:5073/api/auth/admin/register \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Admin User",
    "email": "admin@test.com",
    "password": "Admin@123"
  }'
```
**Save the JWT token from the response**

---

### Step 2: Create Policies (Admin)
```bash
# Create Policy 1
curl -X POST http://localhost:5073/api/admin/policies \
  -H "Authorization: Bearer YOUR_ADMIN_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "policyName": "Health Insurance Premium",
    "description": "Comprehensive health coverage for individuals and families",
    "premiumAmount": 5000,
    "isActive": true
  }'

# Create Policy 2
curl -X POST http://localhost:5073/api/admin/policies \
  -H "Authorization: Bearer YOUR_ADMIN_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "policyName": "Life Insurance",
    "description": "Term life insurance with full coverage",
    "premiumAmount": 8000,
    "isActive": true
  }'

# Create Policy 3
curl -X POST http://localhost:5073/api/admin/policies \
  -H "Authorization: Bearer YOUR_ADMIN_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "policyName": "Auto Insurance",
    "description": "Comprehensive vehicle insurance",
    "premiumAmount": 3000,
    "isActive": true
  }'
```

---

### Step 3: Register Regular User
```bash
curl -X POST http://localhost:5073/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Jane Smith",
    "email": "jane.smith@test.com",
    "password": "User@123"
  }'
```
**Save the user JWT token from the response**

---

### Step 4: Browse Policies (User)
```bash
# Get all policies
curl -X GET http://localhost:5073/api/policies/policy

# Get policy by ID
curl -X GET http://localhost:5073/api/policies/policy/1

# Search by amount range
curl -X GET "http://localhost:5073/api/policies/searchPolicies?minAmount=2000&maxAmount=6000"

# Get active policies
curl -X GET "http://localhost:5073/api/policies/policyByStatus?isActive=true"
```

---

### Step 5: Enroll in Policies (User)
```bash
# Enroll in Policy 1
curl -X POST http://localhost:5073/api/policies/1/enroll \
  -H "Authorization: Bearer YOUR_USER_TOKEN"

# Enroll in Policy 2
curl -X POST http://localhost:5073/api/policies/2/enroll \
  -H "Authorization: Bearer YOUR_USER_TOKEN"
```

---

### Step 6: Check My Enrollments (User)
```bash
curl -X GET http://localhost:5073/api/my/enrollments \
  -H "Authorization: Bearer YOUR_USER_TOKEN"
```

---

### Step 7: Review Enrollments (Admin)
```bash
# Get pending enrollments
curl -X GET "http://localhost:5073/api/admin/enrollments?status=Pending" \
  -H "Authorization: Bearer YOUR_ADMIN_TOKEN"

# Approve enrollment (use enrollment ID from previous response)
curl -X POST http://localhost:5073/api/admin/enrollments/1/approve \
  -H "Authorization: Bearer YOUR_ADMIN_TOKEN"

# Reject enrollment
curl -X POST http://localhost:5073/api/admin/enrollments/2/reject \
  -H "Authorization: Bearer YOUR_ADMIN_TOKEN"
```

---

### Step 8: Update Policy (Admin)
```bash
# Update policy details
curl -X PUT http://localhost:5073/api/admin/policies/1 \
  -H "Authorization: Bearer YOUR_ADMIN_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "id": 1,
    "policyName": "Health Insurance Premium Plus",
    "description": "Enhanced comprehensive health coverage",
    "premiumAmount": 5500,
    "isActive": true
  }'

# Deactivate a policy
curl -X PATCH http://localhost:5073/api/admin/policies/3/status \
  -H "Authorization: Bearer YOUR_ADMIN_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "isActive": false
  }'
```

---

## 7. Error Responses

All endpoints may return error responses in the following format:

**400 Bad Request:**
```json
{
  "traceId": "guid-here",
  "data": "Error message describing the problem"
}
```

**401 Unauthorized:**
```json
{
  "traceId": "guid-here",
  "data": "User not authenticated"
}
```

**403 Forbidden:**
```json
{
  "traceId": "guid-here",
  "data": "Insufficient permissions"
}
```

---

## 8. Notes

1. **JWT Token**: After login or registration, you'll receive a JWT token. Use this token in the `Authorization` header for protected endpoints.
   
2. **Token Format**: `Authorization: Bearer YOUR_JWT_TOKEN_HERE`

3. **Admin Endpoints**: Endpoints under `/api/admin/*` require an admin role token.

4. **User Endpoints**: Endpoints under `/api/policies/*/enroll` and `/api/my/*` require any authenticated user token.

5. **TraceId**: Each response includes a unique `traceId` for debugging and tracking purposes.

6. **Dates**: All dates are in ISO 8601 format.

7. **Premium Amount**: Stored as integer (in the smallest currency unit, e.g., cents).

---

## 9. Postman Collection

You can import these cURL commands into Postman or create environment variables for:
- `base_url`: http://localhost:5073
- `admin_token`: Your admin JWT token
- `user_token`: Your user JWT token

This will make testing more efficient and organized.
