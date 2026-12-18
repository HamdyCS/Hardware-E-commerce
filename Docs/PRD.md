# Product Requirements Document (PRD)
## Hardware E-commerce Platform

| Document Information | Details |
|---|---|
| Project Name | Hardware E-commerce Platform |
| Document Type | Product Requirements Document (PRD) |
| Version | 1.0 |
| Status | Draft – Derived from BRD v3.0 |
| Source | Hardware E-commerce Platform – BRD v3.0 |
| Target Market | Egypt |
| Primary Currency | EGP |
| Supported Languages | Arabic and English |

---

# 1. Document Purpose

This Product Requirements Document (PRD) translates the business requirements in BRD v3.0 into a structured product definition consisting of:

- **Epics:** Large product capabilities that support a business objective.
- **Features:** Specific product functionality within an Epic.
- **User Stories:** User-centered descriptions of what a user needs to accomplish and why.
- **Acceptance Criteria:** Observable conditions that must be met for a User Story to be accepted.

This document describes product behavior, not the technical implementation. Architecture, database design, API contracts, technology choices, and implementation tasks belong in later technical-design and planning documents.

**Source status:** The BRD is marked “Final Review – Pending Client Approval.” This PRD is consequently a draft derived from BRD v3.0 and should be baselined after the BRD receives client approval.

# 2. Product Overview

The Hardware E-commerce Platform is a centralized commerce and business-operations platform for an Egyptian computer hardware and accessories retailer.

It combines a customer-facing e-commerce website with an administrative and operational workspace. It supports online and physical branch sales, multiple warehouses, individual and business customers, payments, shipping, returns, customer support, and business reporting.

# 3. Product Goals

| ID | Product Goal |
|---|---|
| PG-01 | Establish a professional online shopping channel. |
| PG-02 | Centralize online and physical branch sales operations. |
| PG-03 | Manage products and inventory across multiple warehouses. |
| PG-04 | Prevent inventory inconsistencies and overselling. |
| PG-05 | Improve customer shopping and order-tracking experiences. |
| PG-06 | Support individual and approved business customers. |
| PG-07 | Automate order, payment, and notification processes. |
| PG-08 | Provide flexible employee access management through permissions. |
| PG-09 | Improve business reporting and operational visibility. |
| PG-10 | Support future business expansion. |

# 4. Users and Account Types

The platform has three primary account types:

1. **Customer:** A customer account may represent an individual or a business customer.
2. **Admin:** Has full administrative access and manages the platform, employees, permissions, and business operations.
3. **Employee:** A staff account created by Admin. Its access is determined by individually assigned permissions.

Business customers must have their business accounts approved before accessing B2B purchasing features. Individual customers cannot use installment payments.

## 4.1 Permission Model

The platform uses Permission-Based Access Control as the primary employee authorization model, rather than predefined job roles.

- Admin creates employee accounts.
- Admin assigns permissions directly or selects a reusable Permission Template.
- Admin can modify an employee's permissions independently after applying a template.
- Employees cannot grant themselves permissions.
- Employees cannot perform operations for which they lack the required permission.
- Admin retains full administrative access.
- Customer accounts cannot access administrative functions.

Permission examples include `Products.View`, `Products.Create`, `Orders.View`, `Orders.Confirm`, `Inventory.Adjust`, `Inventory.Transfer`, `Sales.Create`, `Returns.Approve`, and `Reports.Export`.

# 5. Scope and Constraints

## 5.1 In Scope

Customer e-commerce, admin dashboard, employee management, permission management, catalog, search and filtering, PC Builder, cart and checkout, order management, branch sales, multi-warehouse inventory, Paymob payments, simulated Bosta shipping, promotions, returns, B2B portal, installments, customer support, notifications, reports, PDF invoices, Arabic and English support.

## 5.2 Confirmed Business Constraints

- Initial market: Egypt.
- Currency: EGP.
- Payment requests originating from outside Egypt must be rejected.
- Customers must authenticate before completing a purchase.
- Business customers require account approval before using B2B purchasing features.
- Installments are only for approved business customers.
- Installment duration is three months; each monthly installment is one-third of the total.
- Bosta integration is simulated, not a live production integration.
- The company handles manufacturing-defect returns within 15 days, subject to review and approval.
- Manufacturer and distributor warranty claims are outside the company's responsibility.

# 6. Epic and Feature Breakdown

The following hierarchy is the product backlog structure: **Epic → Feature → User Story → Acceptance Criteria**.

---

# EPIC 01 – Customer Accounts and Authentication

**Goal:** Allow customers to create and manage accounts and require authentication before completing purchases.

## Feature 1.1 – Customer Registration and Sign-In

### US-01.1.1 – Register an Account
As a visitor, I want to create a customer account so that I can use customer shopping and order features.

**Acceptance Criteria**
- The visitor can submit the information required by the registration process.
- A successfully registered user receives a customer account.
- The user can sign in using the created account.
- An unauthenticated visitor cannot complete checkout.

### US-01.1.2 – Sign In
As a registered customer, I want to sign in so that I can access my account and purchases.

**Acceptance Criteria**
- A customer can submit their account credentials.
- Valid credentials grant access to the customer account.
- Invalid credentials do not grant access.

## Feature 1.2 – Customer Profile and Addresses

### US-01.2.1 – Manage My Profile
As a customer, I want to view and manage my account information so that my details remain current.

**Acceptance Criteria**
- The customer can view their account information.
- The customer can update editable profile information.

### US-01.2.2 – Manage Delivery Addresses
As a customer, I want to manage delivery addresses so that I can select an address during checkout.

**Acceptance Criteria**
- The customer can add and manage delivery addresses.
- The customer can select a delivery address during checkout.
- The selected address is associated with the resulting order.

---

# EPIC 02 – Employee and Permission Management

**Goal:** Allow Admin to create employee accounts and control their access through granular permissions and reusable templates.

## Feature 2.1 – Employee Account Management

### US-02.1.1 – Create an Employee Account
As an Admin, I want to create employee accounts so that staff can access the operational workspace.

**Acceptance Criteria**
- Only Admin can create employee accounts.
- An employee account is created with no access beyond the permissions assigned to it.
- Admin can assign permissions during employee creation.

### US-02.1.2 – Manage Employee Accounts
As an Admin, I want to manage employee accounts so that I can maintain staff access.

**Acceptance Criteria**
- Admin can view employee accounts.
- Admin can update employee account information.
- Employee account management is restricted to Admin.

## Feature 2.2 – Direct Permission Assignment

### US-02.2.1 – Assign Permissions to an Employee
As an Admin, I want to assign individual permissions to an employee so that the employee can perform only authorized operations.

**Acceptance Criteria**
- Admin can assign individual permissions to an employee.
- Admin can modify the employee's assigned permissions.
- An employee cannot grant themselves additional permissions.
- An employee cannot access an operation without its required permission.

### US-02.2.2 – Enforce Permission-Based Access
As the business, I want employee operations to be restricted by assigned permissions so that unauthorized actions are prevented.

**Acceptance Criteria**
- An employee with the required permission can access the corresponding operation.
- An employee without the required permission is denied access to that operation.
- Customer accounts cannot access administrative functions.
- Admin retains full administrative access.

## Feature 2.3 – Permission Templates

### US-02.3.1 – Create a Permission Template
As an Admin, I want to create reusable permission templates so that I can assign common permission groups efficiently.

**Acceptance Criteria**
- Admin can create a template containing selected permissions.
- Admin can give the template a name.
- The template can subsequently be selected when creating or configuring an employee.

### US-02.3.2 – Manage Permission Templates
As an Admin, I want to edit and delete permission templates so that reusable permission groups remain relevant.

**Acceptance Criteria**
- Admin can edit an existing template.
- Admin can delete a template when appropriate.
- Template management is restricted to Admin.

### US-02.3.3 – Apply and Customize a Template
As an Admin, I want to apply a template to an employee and then customize the employee's permissions so that the employee's actual access matches their responsibilities.

**Acceptance Criteria**
- Admin can select a template when creating an employee.
- The template's permissions are assigned to the employee.
- Admin can modify the employee's permissions independently afterward.
- Changes to an employee's assigned permissions determine that employee's access.

---

# EPIC 03 – Product Catalog Management

**Goal:** Provide a manageable catalog of computer hardware and accessories for customers and business operations.

## Feature 3.1 – Product Management

### US-03.1.1 – Create a Product
As an authorized employee, I want to create a product so that it can be managed and offered for sale.

**Acceptance Criteria**
- A user with the required product-creation permission can create a product.
- A product includes its name, unique SKU, brand, category, description, images, technical specifications, price, and available quantity.
- Warranty information can be displayed when supplied by the manufacturer.
- Each product has a unique SKU.

### US-03.1.2 – Update a Product
As an authorized employee, I want to update product information so that the catalog remains accurate.

**Acceptance Criteria**
- A user with the required update permission can update product information.
- Updated information is reflected in the product details presented by the platform.

### US-03.1.3 – Manage Product Availability and Pricing
As an authorized employee, I want product pricing and availability to be maintained so that customers see current product information.

**Acceptance Criteria**
- Product details display the price.
- A discounted price is displayed when applicable.
- Product availability reflects the platform's inventory information.

## Feature 3.2 – Category and Attribute Management

### US-03.2.1 – Manage Product Categories
As an authorized employee, I want to manage product categories so that products can be organized for browsing.

**Acceptance Criteria**
- The catalog supports the initial categories listed in the BRD, including processors, graphics cards, motherboards, RAM, storage, power supplies, cases, coolers, monitors, peripherals, laptops, and prebuilt PCs.
- Products can be associated with a category.

### US-03.2.2 – Manage Category-Specific Attributes
As an authorized employee, I want to manage category-specific product attributes so that each product category can expose relevant specifications.

**Acceptance Criteria**
- Category-specific attributes can be added and managed through the administrative interface.
- Managing attributes does not require changing the available category structure.
- Product filtering can use relevant category attributes.

## Feature 3.3 – Homepage Content

### US-03.3.1 – Manage Homepage Sections
As an Admin, I want to manage homepage sections and their order so that I can control the customer-facing homepage.

**Acceptance Criteria**
- The homepage supports featured products, best sellers, new arrivals, special offers, gaming builds, brands, and recently viewed products.
- Admin can manage homepage sections.
- Admin can control the order in which homepage sections appear.

---

# EPIC 04 – Product Discovery and Shopping

**Goal:** Help customers discover, evaluate, and select products.

## Feature 4.1 – Browse and Search

### US-04.1.1 – Browse Categories
As a customer, I want to browse product categories so that I can find products of interest.

**Acceptance Criteria**
- Customers can view the available product categories.
- Customers can browse products within a category.

### US-04.1.2 – Search for Products
As a customer, I want to search the catalog so that I can find a specific product.

**Acceptance Criteria**
- The website provides a product search bar.
- Search results show matching products.

### US-04.1.3 – Filter Products
As a customer, I want to filter products using relevant specifications so that I can narrow down the catalog.

**Acceptance Criteria**
- Customers can filter by category-specific attributes.
- Graphics card filters can include GPU model, VRAM, memory type, and brand.
- Processor filters can include CPU socket, cores, threads, and generation.

## Feature 4.2 – Product Details and Comparison

### US-04.2.1 – View Product Details
As a customer, I want to view full product details so that I can make an informed purchase decision.

**Acceptance Criteria**
- Product details display name, SKU, brand, category, description, images, technical specifications, price, availability, and customer reviews.
- A discounted price is shown when applicable.
- Related products are displayed.
- Manufacturer warranty information is displayed when available.

### US-04.2.2 – Compare Products
As a customer, I want to compare products so that I can evaluate their differences.

**Acceptance Criteria**
- Customers can select products for comparison.
- The platform presents the selected products' available information for comparison.

## Feature 4.3 – Favorites and Recently Viewed

### US-04.3.1 – Save Favorite Products
As a customer, I want to save favorite products so that I can return to them later.

**Acceptance Criteria**
- A signed-in customer can save a product to favorites.
- The customer can view saved favorite products.

### US-04.3.2 – View Recently Viewed Products
As a customer, I want to see recently viewed products so that I can return to products I explored earlier.

**Acceptance Criteria**
- The homepage can display recently viewed products.

---

# EPIC 05 – Smart PC Builder

**Goal:** Allow customers to configure a custom PC and identify incompatible components before adding the build to the cart.

## Feature 5.1 – Component Selection

### US-05.1.1 – Build a Custom PC
As a customer, I want to select PC components so that I can create a custom computer configuration.

**Acceptance Criteria**
- The builder supports CPU, motherboard, RAM, GPU, storage, PSU, PC case, and CPU cooler.
- Customers can select components for a configuration.
- The platform calculates the total configuration price.

## Feature 5.2 – Compatibility Validation

### US-05.2.1 – Validate Component Compatibility
As a customer, I want the platform to identify incompatible components so that I do not create an invalid PC configuration.

**Acceptance Criteria**
- The platform checks compatibility between selected components.
- Incompatible components are identified to the customer.
- The customer is notified about compatibility issues before adding the configuration to the cart.
- Example: a motherboard supporting an LGA1700 CPU socket is not treated as compatible with a processor requiring an AM5 socket.

## Feature 5.3 – Save, Share, and Purchase Builds

### US-05.3.1 – Save a PC Configuration
As a customer, I want to save a PC configuration so that I can return to it later.

**Acceptance Criteria**
- The customer can save a configuration.
- The customer can access saved configurations.

### US-05.3.2 – Share a PC Configuration
As a customer, I want to share a PC configuration so that another person can view it.

**Acceptance Criteria**
- The customer can initiate sharing of a saved configuration.
- The shared configuration can be viewed by its intended recipient.

### US-05.3.3 – Add a Complete Build to Cart
As a customer, I want to add my complete PC configuration to the shopping cart so that I can purchase its components together.

**Acceptance Criteria**
- The customer can add the entire configuration to the cart.
- The configuration's components and total price are represented in the cart.
- Predefined PC configurations can also be displayed.

---

# EPIC 06 – Shopping Cart and Checkout

**Goal:** Allow authenticated customers to review selected products, apply discounts, choose delivery and payment details, and submit orders.

## Feature 6.1 – Shopping Cart

### US-06.1.1 – Manage Cart Items
As a customer, I want to add, remove, and update product quantities in my cart so that I can prepare my order.

**Acceptance Criteria**
- Customers can add products to the cart.
- Customers can remove products from the cart.
- Customers can update quantities.
- The cart displays product prices and subtotal.

### US-06.1.2 – Review Order Costs
As a customer, I want to see discounts, shipping costs, and the final total so that I understand the amount payable.

**Acceptance Criteria**
- The cart supports coupon codes.
- Shipping costs are displayed.
- The final order total includes applicable discounts and shipping charges.

## Feature 6.2 – Checkout

### US-06.2.1 – Complete Checkout
As an authenticated customer, I want to provide delivery and payment details and review my order so that I can place it.

**Acceptance Criteria**
- Checkout requires an authenticated customer account.
- Checkout requires a delivery address.
- Checkout requires a selected payment method.
- The customer can review order details before confirmation.
- Guest users may browse and use available shopping features but must register or sign in before completing a purchase.

### US-06.2.2 – Validate Product Availability
As a customer, I want product availability checked before order confirmation so that I cannot complete an order for unavailable stock.

**Acceptance Criteria**
- Product availability is validated before order confirmation.
- The platform prevents selling more units than are available, including when customers attempt to buy the last unit concurrently.

## Feature 6.3 – Shipping Cost at Checkout

### US-06.3.1 – Calculate Shipping by Governorate
As a customer, I want shipping cost calculated from my delivery governorate so that the order total reflects the applicable delivery charge.

**Acceptance Criteria**
- Shipping cost is determined using the delivery governorate.
- The applicable shipping charge is included in the order total.
- Admin can manage shipping prices for governorates.

---

# EPIC 07 – Payment Management

**Goal:** Support the agreed payment methods and maintain accurate, traceable payment processing.

## Feature 7.1 – Cash on Delivery

### US-07.1.1 – Place a COD Order
As a customer, I want to place an order using Cash on Delivery so that I can pay when the order is delivered.

**Acceptance Criteria**
- COD is available as a payment method.
- A COD order is created without an online payment transaction.
- COD order creation updates inventory immediately.
- An employee must contact the customer and confirm the order before fulfillment continues.

## Feature 7.2 – Online Card Payment through Paymob

### US-07.2.1 – Pay Online
As a customer, I want to pay by card through Paymob so that I can complete an online payment.

**Acceptance Criteria**
- Paymob is the selected online payment provider.
- The platform supports payment initiation and confirmation.
- A successfully completed online payment automatically confirms the payment and order.
- Payment status is recorded and traceable.

### US-07.2.2 – Handle Failed Payments and Retries
As a customer, I want to retry a failed payment so that I can complete my purchase without creating duplicate orders.

**Acceptance Criteria**
- A failed payment is recorded as failed.
- The customer can retry payment.
- Payment retries do not create duplicate orders.
- Failed payment attempts do not cause repeated inventory deductions.

### US-07.2.3 – Process Payment Notifications Safely
As the business, I want repeated payment notifications to be handled safely so that one payment is not processed more than once.

**Acceptance Criteria**
- Repeated notifications for the same payment do not repeat the same financial operation.
- Payment status remains traceable.

## Feature 7.3 – Geographic Payment Restriction

### US-07.3.1 – Reject Payments Originating Outside Egypt
As the business, I want payment requests originating outside Egypt to be rejected so that the platform follows its geographic restriction.

**Acceptance Criteria**
- Payment attempts identified as originating outside Egypt are rejected.
- Payment requests originating from Egypt can proceed through the applicable payment flow.

## Feature 7.4 – Refunds

### US-07.4.1 – Handle Eligible Online Refunds
As an authorized employee, I want eligible online payment refunds to be handled so that cancelled or returned orders can be financially reconciled.

**Acceptance Criteria**
- Eligible cancelled online orders are handled through the refund process.
- Eligible approved returns paid by card require a refund.
- COD cancellations do not require a financial refund.
- Refund processing is traceable.

## Feature 7.5 – Business Installment Payments

### US-07.5.1 – Use an Installment Plan
As an approved business customer, I want to purchase using a three-month installment plan so that I can pay in scheduled monthly amounts.

**Acceptance Criteria**
- Installments are available only to approved business customers.
- Individual customers cannot use installments.
- The installment period is three months.
- Each monthly installment represents one-third of the total amount.
- The system maintains installment schedules and payment records.

---

# EPIC 08 – Order Management and Fulfillment

**Goal:** Manage the order lifecycle from creation through delivery, cancellation, or return.

## Feature 8.1 – Order Creation and Details

### US-08.1.1 – Create an Order
As a customer, I want an order created from my confirmed checkout so that the business can process my purchase.

**Acceptance Criteria**
- Each order has a unique order number.
- The order records customer information, products, quantities, product prices, discounts, shipping cost, delivery address, payment method, payment status, order status, and creation date.
- Online payment success automatically confirms the order.
- COD orders are created pending employee contact and confirmation.

## Feature 8.2 – Order Status Management

### US-08.2.1 – Track Order Status
As a customer, I want to track my order so that I know its progress.

**Acceptance Criteria**
- Customers can view their order status.
- The platform supports: Pending, Confirmed, Processing, Ready for Shipping, Shipped, Out for Delivery, Delivered, Cancelled, and Returned.
- Order status changes are retained in order history.

### US-08.2.2 – Update Order Status
As an authorized employee, I want to update an order's status so that fulfillment progress is reflected accurately.

**Acceptance Criteria**
- Employees can update order status only when they have the required permission.
- Status changes are recorded in the order history.
- The employee responsible for important operations can be identified through the audit history.

## Feature 8.3 – Order Cancellation

### US-08.3.1 – Cancel an Eligible Order
As a customer, I want to cancel an eligible order so that I can stop an order before it reaches the restricted delivery stage.

**Acceptance Criteria**
- Customers can cancel orders until the order reaches Out for Delivery.
- Customer cancellation through the normal cancellation process is not allowed once the order reaches Out for Delivery.
- Cancelled COD orders do not require a financial refund.
- Eligible cancelled online orders follow the refund process.
- Inventory deducted for the order is restored.
- Inventory is not restored more than once for the same cancellation.

## Feature 8.4 – Order History

### US-08.4.1 – View Order History
As a customer, I want to view my purchase history so that I can review previous orders.

**Acceptance Criteria**
- Customers can view their purchase history.
- The system retains order status changes and related operational activities.

---

# EPIC 09 – Inventory and Warehouse Management

**Goal:** Maintain accurate stock across multiple warehouses and support stock movements and online order fulfillment.

## Feature 9.1 – Warehouse Management

### US-09.1.1 – Manage Warehouses
As an authorized employee, I want to manage warehouse information so that the business can operate multiple stock locations.

**Acceptance Criteria**
- The platform supports multiple warehouses, initially two.
- Additional warehouses can be added in the future.
- Each warehouse has a name and location.
- Product quantities are maintained per warehouse.

## Feature 9.2 – Inventory Visibility

### US-09.2.1 – View Inventory Quantities
As an authorized employee, I want to view inventory quantities so that I can understand stock availability.

**Acceptance Criteria**
- The platform distinguishes Total Quantity, Available Quantity, and Reserved Quantity.
- Authorized employees can view inventory information.

## Feature 9.3 – Stock Operations

### US-09.3.1 – Record Incoming and Outgoing Stock
As an authorized employee, I want to record incoming and outgoing stock so that inventory reflects physical stock movements.

**Acceptance Criteria**
- The platform supports incoming stock.
- The platform supports outgoing stock.
- Stock movements are recorded.

### US-09.3.2 – Adjust Stock
As an authorized employee, I want to adjust stock quantities so that inventory records can be corrected when appropriate.

**Acceptance Criteria**
- Only employees with the required permission can adjust stock.
- Adjustments are recorded in inventory movement history.

### US-09.3.3 – Record Damaged Stock
As an authorized employee, I want to record damaged products separately so that damaged quantities are not treated as ordinary available stock.

**Acceptance Criteria**
- Damaged stock quantities are recorded separately.
- Damaged stock activity is traceable.

### US-09.3.4 – Transfer Stock Between Warehouses
As an authorized employee, I want to transfer stock between warehouses so that inventory can be redistributed.

**Acceptance Criteria**
- Only employees with the required permission can transfer stock.
- The source warehouse quantity decreases by the transferred quantity.
- The destination warehouse quantity increases by the same quantity.
- Total inventory remains unchanged by the transfer.
- The transfer is recorded in inventory movement history.

## Feature 9.4 – Stock Alerts and Monitoring

### US-09.4.1 – Monitor Low and Out-of-Stock Products
As an authorized employee, I want to identify low-stock and out-of-stock products so that the business can respond to stock shortages.

**Acceptance Criteria**
- The platform supports low-stock alerts.
- The platform identifies out-of-stock products.
- Authorized employees can view these conditions.

## Feature 9.5 – Warehouse Selection for Online Orders

### US-09.5.1 – Select a Fulfillment Warehouse
As the business, I want online orders assigned to an appropriate warehouse so that fulfillment follows the business's location priorities.

**Acceptance Criteria**
- Warehouse selection considers product availability.
- Warehouses located in Cairo are prioritized.
- If the required product is unavailable in Cairo, the nearest warehouse to Cairo with the required product is selected.

## Feature 9.6 – Inventory Reporting

### US-09.6.1 – View Inventory Reports
As an authorized employee, I want to view inventory reports so that I can monitor stock and stock movements.

**Acceptance Criteria**
- Reports include total stock, available stock, reserved stock, low-stock products, out-of-stock products, stock movement, and stock value.
- Access to reports depends on assigned permissions.

---

# EPIC 10 – Physical Branch Sales

**Goal:** Record in-person branch sales in the same platform and update the correct warehouse inventory.

## Feature 10.1 – Create a Branch Sale

### US-10.1.1 – Complete a Physical Sale
As an authorized branch employee, I want to create and complete a physical sale so that in-store transactions are recorded.

**Acceptance Criteria**
- An authorized employee can select products and quantities.
- The employee selects the warehouse from which products are issued.
- Completing the sale updates the selected warehouse inventory.
- The transaction is recorded.
- The sale is associated with the responsible employee and branch.

## Feature 10.2 – PDF Sales Invoice

### US-10.2.1 – Generate a Printable Invoice
As an authorized employee, I want to generate a PDF invoice for a completed sale so that it can be printed.

**Acceptance Criteria**
- A completed physical sale can generate a PDF invoice.
- The invoice includes invoice number, branch information, employee information, products, quantities, prices, total amount, and sale date.

---

# EPIC 11 – Shipping Management

**Goal:** Simulate the shipping provider lifecycle and calculate shipping charges by Egyptian governorate.

## Feature 11.1 – Mock Shipping Provider

### US-11.1.1 – Create a Shipment
As an authorized employee or the order fulfillment process, I want a shipment created for an eligible order so that shipping can be tracked.

**Acceptance Criteria**
- The project uses a Mock Shipping Provider to simulate Bosta.
- The simulated process supports shipment creation.
- The simulated provider returns a shipment reference.

### US-11.1.2 – Track Shipment Progress
As a customer or authorized employee, I want to view shipment progress so that I can follow delivery.

**Acceptance Criteria**
- Shipment status can be updated in the simulated integration.
- Shipment progress can be tracked.
- Shipping-related responses are handled by the platform.

## Feature 11.2 – Governorate Shipping Prices

### US-11.2.1 – Configure Shipping Prices
As an Admin, I want to manage shipping prices by governorate so that delivery charges reflect the destination.

**Acceptance Criteria**
- Shipping prices can be managed for Egyptian governorates.
- The applicable price is selected using the customer's delivery governorate.
- The shipping charge is included in the order total.

---

# EPIC 12 – Promotions and Coupons

**Goal:** Allow the business to configure discounts and promotional offers and allow customers to use eligible coupons.

## Feature 12.1 – Promotion Management

### US-12.1.1 – Configure a Promotion
As an Admin, I want to configure promotions so that the business can run sales campaigns.

**Acceptance Criteria**
- The platform supports percentage discounts and fixed-amount discounts.
- The platform supports product-specific and category-specific discounts.
- The platform supports Buy X Get Y and bundle offers.
- Admin can configure start date, end date, maximum usage, usage per customer, minimum order amount, target products, and target categories.

## Feature 12.2 – Coupon Application

### US-12.2.1 – Apply a Coupon
As a customer, I want to apply a coupon to my cart so that I can receive an eligible discount.

**Acceptance Criteria**
- The customer can enter a coupon code in the cart.
- Valid coupons are applied according to their configured conditions.
- Expired or invalid coupons are rejected.
- The customer receives an explanation when a coupon is rejected.

---

# EPIC 13 – Returns Management

**Goal:** Allow customers to submit manufacturing-defect return requests and allow Customer Support to review and record decisions.

## Feature 13.1 – Submit a Return Request

### US-13.1.1 – Request a Return for a Manufacturing Defect
As a customer, I want to submit a return request with evidence of a manufacturing defect so that the company can review the issue.

**Acceptance Criteria**
- The return policy covers manufacturing defects reported within 15 days.
- The customer provides the product, quantity, return reason, problem description, and images showing the defect.
- A submitted request is not automatically approved.

## Feature 13.2 – Review and Decide on Return Requests

### US-13.2.1 – Review a Return Request
As a Customer Support employee, I want to review return request details so that I can evaluate the reported issue.

**Acceptance Criteria**
- Customer Support can review the submitted information.
- The process allows an employee to contact the customer.
- The employee evaluates the reported issue.
- The platform supports Pending Review and Awaiting Customer Contact statuses.

### US-13.2.2 – Approve or Reject a Return
As an authorized employee, I want to approve or reject a return request so that the decision is formally recorded.

**Acceptance Criteria**
- The request can be approved or rejected after review.
- The decision and relevant details are recorded.
- The platform supports Approved, Rejected, and Completed statuses.
- The return process is traceable.

## Feature 13.3 – Return Refund Handling

### US-13.3.1 – Handle the Financial Result of an Approved Return
As the business, I want the financial handling of an eligible return to follow its original payment method so that records remain accurate.

**Acceptance Criteria**
- COD returns do not require an online payment refund.
- Eligible card-paid returns require a refund when approved.
- The refund process is traceable.

---

# EPIC 14 – B2B Business Portal

**Goal:** Provide business customers with an approval-based purchasing experience, bulk requests, quotations, and installment purchases.

## Feature 14.1 – Business Registration and Approval

### US-14.1.1 – Register a Business Account
As a business customer, I want to submit my business information so that I can request access to B2B purchasing.

**Acceptance Criteria**
- A customer can submit business information.
- A business account can request approval.
- B2B purchasing features are available only after approval.

### US-14.1.2 – Review Business Account Requests
As an Admin, I want to manage business account approval so that only approved business customers can use B2B purchasing features.

**Acceptance Criteria**
- Admin can review business account requests.
- Business purchasing access is restricted to approved business accounts.

## Feature 14.2 – Bulk Purchasing and RFQs

### US-14.2.1 – Submit a Bulk Purchase Request
As an approved business customer, I want to request large quantities of products so that the business can prepare a suitable offer.

**Acceptance Criteria**
- Approved business customers can request bulk quantities.
- A request can include multiple products and quantities.

### US-14.2.2 – Submit a Request for Quotation
As an approved business customer, I want to submit an RFQ so that I can receive a quotation for my requested products.

**Acceptance Criteria**
- Approved business customers can submit RFQs.
- The business can review submitted requests.

## Feature 14.3 – Quotations

### US-14.3.1 – Provide a Quotation
As an authorized business employee, I want to provide a quotation for an RFQ so that the business customer can review the offer.

**Acceptance Criteria**
- The business can provide a quotation in response to an RFQ.
- The business customer can receive and view the quotation.

### US-14.3.2 – Accept or Reject a Quotation
As an approved business customer, I want to accept or reject a quotation so that I can decide whether to proceed.

**Acceptance Criteria**
- The business customer can accept a quotation.
- The business customer can reject a quotation.
- An accepted quotation can be converted into an order.

### US-14.3.3 – Convert an Accepted Quotation to an Order
As an approved business customer, I want an accepted quotation converted into an order so that the purchase can proceed.

**Acceptance Criteria**
- An accepted quotation can be converted into an order.
- The resulting order is available in the business customer's purchase history.

## Feature 14.4 – Business Installments

### US-14.4.1 – View Installment Schedule
As an approved business customer, I want to view my installment schedule so that I know the amount assigned to each month.

**Acceptance Criteria**
- Installments are available only to approved business customers.
- The installment period is three months.
- Each installment equals one-third of the total order amount.
- The platform maintains installment schedules and payment records.
- Individual customers cannot use installment payments.

---

# EPIC 15 – Customer Support

**Goal:** Allow customers to submit inquiries and complaints and allow Customer Support employees to handle and record interactions.

## Feature 15.1 – Submit Support Requests

### US-15.1.1 – Contact Customer Support
As a customer, I want to submit an inquiry or complaint so that I can receive assistance.

**Acceptance Criteria**
- The platform provides a support system.
- Customers can submit inquiries and complaints.

## Feature 15.2 – Handle Customer Requests

### US-15.2.1 – Review Customer Context
As a Customer Support employee, I want to view relevant customer and order information so that I can handle requests with the necessary context.

**Acceptance Criteria**
- Customer Support employees can view customer information.
- They can view relevant orders, subject to assigned permissions.

### US-15.2.2 – Respond and Record Contact Activities
As a Customer Support employee, I want to respond to inquiries and record contact activities so that customer interactions are traceable.

**Acceptance Criteria**
- Customer Support employees can respond to inquiries.
- They can handle complaints.
- They can review return requests.
- Customer contact activities can be recorded.

---

# EPIC 16 – Notifications

**Goal:** Keep customers informed about important order, return, and promotional events.

## Feature 16.1 – In-App Notifications

### US-16.1.1 – Receive In-App Notifications
As a customer, I want to receive in-app notifications so that I can see important updates in my account.

**Acceptance Criteria**
- Notifications are available inside the platform.
- Supported events include order confirmed, shipped, out for delivery, delivered, cancelled, return approved, return rejected, and promotions.

## Feature 16.2 – Email Notifications

### US-16.2.1 – Receive Email Notifications
As a customer, I want to receive email notifications about relevant events so that I can stay informed outside the platform.

**Acceptance Criteria**
- Email notifications are supported.
- Supported events include order confirmed, shipped, out for delivery, delivered, cancelled, return approved, return rejected, and promotions.

---

# EPIC 17 – Reports and Analytics

**Goal:** Provide authorized users with visibility into sales, inventory, customers, and financial performance.

## Feature 17.1 – Sales Reports

### US-17.1.1 – View Sales Performance
As an authorized user, I want to view sales reports so that I can understand sales performance.

**Acceptance Criteria**
- Sales reports include total sales, daily sales, monthly sales, best-selling products, least-selling products, and average order value.
- Access depends on assigned permissions.

## Feature 17.2 – Inventory Reports

### US-17.2.1 – View Inventory Performance
As an authorized user, I want to view inventory reports so that I can monitor stock levels and movements.

**Acceptance Criteria**
- Inventory reports include total stock, low-stock products, out-of-stock products, inventory movement, and stock value.
- Access depends on assigned permissions.

## Feature 17.3 – Customer Reports

### US-17.3.1 – View Customer Reports
As an authorized user, I want to view customer reports so that I can understand customer activity.

**Acceptance Criteria**
- Customer reports include total customers, top customers, new customers, and repeat purchases.
- Access depends on assigned permissions.

## Feature 17.4 – Financial Reports

### US-17.4.1 – View Financial Reports
As an authorized user, I want to view financial reports so that I can monitor financial performance.

**Acceptance Criteria**
- Financial reports include revenue, refunds, sales by payment method, and net sales.
- Access depends on assigned permissions.

## Feature 17.5 – Export Reports

### US-17.5.1 – Export Reports
As an authorized user, I want to export available reports so that I can use them outside the platform.

**Acceptance Criteria**
- Available reports can be exported to Excel.
- Available reports can be exported to PDF.
- Export access depends on assigned permissions.

---

# EPIC 18 – Audit History

**Goal:** Maintain traceability for important business operations and identify the employee responsible.

## Feature 18.1 – Record Important Operations

### US-18.1.1 – Maintain Audit History
As the business owner, I want important business operations recorded so that actions can be reviewed and responsibility can be established.

**Acceptance Criteria**
- The audit history records employee account changes.
- It records permission changes.
- It records product updates.
- It records inventory adjustments and warehouse transfers.
- It records order status changes.
- It records return decisions.
- It records physical branch sales.
- The responsible employee can be identified for recorded operations.

---

# EPIC 19 – Localization and Responsive Experience

**Goal:** Make the customer website usable in the supported languages and across common device sizes.

## Feature 19.1 – Arabic and English

### US-19.1.1 – Use the Website in Arabic or English
As a customer, I want to use the platform in Arabic or English so that I can shop in my preferred supported language.

**Acceptance Criteria**
- The platform supports Arabic.
- The platform supports English.
- The customer-facing experience supports both languages.

## Feature 19.2 – Responsive Website

### US-19.2.1 – Use the Website Across Devices
As a customer, I want the website to work on desktop, tablet, and mobile devices so that I can shop using my available device.

**Acceptance Criteria**
- The customer website works across desktop devices.
- The customer website works across tablet devices.
- The customer website works across mobile devices.

---

# 8. Cross-Cutting Business Rules

These rules apply across multiple Epics and must be considered when implementing and testing related stories.

| Rule ID | Business Rule |
|---|---|
| BR-01 | Customers must authenticate before completing a purchase. |
| BR-02 | Payment requests originating outside Egypt must be rejected. |
| BR-03 | The primary currency is EGP. |
| BR-04 | Individual customers cannot use installments. |
| BR-05 | Only approved business customers can use B2B purchasing and installments. |
| BR-06 | Business installments last three months, with one-third of the total due each month. |
| BR-07 | Product availability must be validated before order confirmation. |
| BR-08 | Concurrent purchases must not cause overselling. |
| BR-09 | Payment retries must not create duplicate orders or repeated inventory deductions. |
| BR-10 | Repeated payment notifications must not repeat the same financial operation. |
| BR-11 | Successful online payment automatically confirms payment and the order. |
| BR-12 | COD orders are created without an online payment transaction and require employee contact and confirmation before fulfillment proceeds. |
| BR-13 | COD order creation updates inventory immediately. |
| BR-14 | Customer cancellation is allowed until Out for Delivery; it is not allowed through the normal process afterward. |
| BR-15 | Cancelled orders restore deducted inventory only once. |
| BR-16 | Warehouse transfers decrease source stock and increase destination stock by the same amount. |
| BR-17 | Online order fulfillment prioritizes Cairo warehouses, then the nearest warehouse to Cairo with available stock. |
| BR-18 | Shipping cost is based on the delivery governorate. |
| BR-19 | Returns are limited to manufacturing defects reported within 15 days and require review; they are not automatically approved. |
| BR-20 | Manufacturer and distributor warranty claims are outside the company's responsibility. |
| BR-21 | Employee access is determined by assigned permissions; templates are reusable permission groupings and do not replace the employee's actual assigned permissions. |
| BR-22 | Important business operations must be recorded in audit history with the responsible employee identifiable. |

# 9. Non-Functional Product Requirements

| ID | Requirement | Product Expectation |
|---|---|---|
| NFR-01 | Usability | The platform provides an easy-to-use interface. |
| NFR-02 | Responsiveness | The customer website works on desktop, tablet, and mobile. |
| NFR-03 | Localization | Arabic and English are supported. |
| NFR-04 | Currency | EGP is the initial operating currency. |
| NFR-05 | Security | Customer and business data are protected. |
| NFR-06 | Access Control | Employees access only authorized operations. |
| NFR-07 | Scalability | The platform supports future business growth. |
| NFR-08 | Maintainability | Business data and configurations can be managed without unnecessary system changes. |
| NFR-09 | Traceability | Important business operations are recorded. |
| NFR-10 | Reliability | Critical sales, payment, and inventory operations maintain consistent business records. |

The BRD does not define numeric performance targets, availability targets, recovery objectives, or detailed security standards. These should not be invented in this PRD; they can be specified in a later non-functional requirements or technical-design document if the stakeholders provide them.

# 10. Product-Level Acceptance Checklist

The product's high-level acceptance must verify that:

1. Customers can browse and purchase products, and must authenticate before completing purchases.
2. Individual and approved business customers are supported.
3. Admin can create employees and assign permissions.
4. Permission templates can be created and used.
5. Employees cannot access unauthorized operations.
6. Customers can build compatible PC configurations.
7. Supported payment methods work according to the business rules.
8. Paymob payment operations are handled correctly.
9. Payment retries and duplicate notifications do not cause duplicate processing.
10. Inventory is updated according to the defined rules.
11. Multiple warehouses can be managed.
12. Physical branch sales update the correct warehouse and generate printable PDF invoices.
13. Online fulfillment follows the Cairo-first warehouse priority.
14. Shipping prices are calculated by governorate.
15. The Bosta shipping lifecycle is simulated.
16. Eligible orders can be cancelled before Out for Delivery.
17. Manufacturing-defect returns follow the 15-day review and approval process.
18. Approved business customers can use three-month installments.
19. Authorized users can view and export reports.
20. Important business operations are recorded in audit history.
21. Payment requests originating outside Egypt are rejected.
22. The platform supports Arabic and English and a responsive customer website.

# 11. Dependencies and External Integrations

| Integration / Dependency | Provider or Source | Product Scope |
|---|---|---|
| Online payments | Paymob | Online card payment processing, payment status, retries, and eligible refunds. |
| Shipping | Mock Shipping Provider (simulating Bosta) | Shipment creation, reference, status updates, and tracking simulation. |
| Email | Email Service Provider | Transactional email notifications. |
| Document generation | PDF export capability | Printable invoices and PDF reports. |
| Spreadsheet export | Excel export capability | Report exports. |

# 12. Risks and Product Considerations

| Risk | Potential Product Impact |
|---|---|
| Incorrect inventory data | Overselling or displaying unavailable products. |
| Duplicate payment processing | Incorrect financial records. |
| Failed payment notifications | Orders may remain in an incorrect state. |
| Unauthorized employee access | Unauthorized business operations. |
| Incorrect warehouse selection | Increased fulfillment costs or delays. |
| Incorrect shipping prices | Financial discrepancies. |
| Unapproved return requests | Financial and operational losses. |
| Incorrect installment records | Financial tracking problems. |
| Inaccurate branch sales records | Inventory inconsistencies. |

# 13. Traceability to the BRD

The Epics in this PRD are derived from the following BRD areas:

| PRD Epic | BRD Sections |
|---|---|
| EPIC 01 – Customer Accounts and Authentication | 7, 10 |
| EPIC 02 – Employee and Permission Management | 7 |
| EPIC 03 – Product Catalog Management | 8 |
| EPIC 04 – Product Discovery and Shopping | 8 |
| EPIC 05 – Smart PC Builder | 9 |
| EPIC 06 – Shopping Cart and Checkout | 10, 15 |
| EPIC 07 – Payment Management | 10, 11, 19 |
| EPIC 08 – Order Management and Fulfillment | 12 |
| EPIC 09 – Inventory and Warehouse Management | 13 |
| EPIC 10 – Physical Branch Sales | 14 |
| EPIC 11 – Shipping Management | 15 |
| EPIC 12 – Promotions and Coupons | 16 |
| EPIC 13 – Returns Management | 17, 18 |
| EPIC 14 – B2B Business Portal | 19 |
| EPIC 15 – Customer Support | 20 |
| EPIC 16 – Notifications | 20 |
| EPIC 17 – Reports and Analytics | 21 |
| EPIC 18 – Audit History | 22 |
| EPIC 19 – Localization and Responsive Experience | 4, 23 |

# 14. Assumptions and Items Not Specified in the BRD

This PRD intentionally does not invent product behavior where the BRD does not define it. The following details remain for product/design or stakeholder clarification if they are needed before implementation:

- Exact registration fields and identity-verification process.
- Exact profile fields customers and employees can edit.
- Exact product comparison limits and comparison layout.
- Exact search ranking and sorting behavior.
- Exact low-stock threshold configuration.
- Detailed product attribute data types and validation rules.
- Exact employee account lifecycle (for example, activation, suspension, and deactivation behavior).
- Exact permission catalog for every operation.
- Exact order status transition matrix and which employee permissions govern each transition.
- Exact shipping price values for each governorate.
- Exact promotion stacking and discount-priority rules.
- Detailed RFQ and quotation fields, validity periods, and negotiation rules.
- Detailed installment due dates, overdue handling, and payment collection process.
- Exact notification preferences and delivery-failure behavior.
- Numeric performance, availability, backup, and recovery targets.
- Exact business definitions and calculation formulas for revenue, net sales, and stock value.

These are not treated as approved requirements unless confirmed by the business.

# 15. Document Status and Change Control

| Item | Status |
|---|---|
| Source BRD | Version 3.0 – Final Review, Pending Client Approval |
| PRD | Version 1.0 – Draft derived from BRD |
| Epic and Feature Breakdown | Included |
| User Stories | Included |
| Acceptance Criteria | Included |
| Technical Architecture | Not part of this document |
| Implementation Tasks | Not part of this document |

Any change to an approved requirement should be evaluated and documented through a requirements change process. After stakeholder approval, this PRD should be baselined and used as the product reference for UX/UI design, technical design, and implementation planning.
