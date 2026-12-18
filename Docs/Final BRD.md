# Hardware E-commerce Platform
## Business Requirements Document (BRD)

| Document Information | Details |
|---|---|
| Project Name | Hardware E-commerce Platform |
| Document Type | Business Requirements Document |
| Version | 3.0 |
| Status | Final Review – Pending Client Approval |
| Target Market | Egypt |
| Primary Currency | EGP |
| Supported Languages | Arabic & English |

---

# 1. Executive Summary

The client operates a computer hardware and accessories business in Egypt, selling products through physical branches, phone calls, and social media.

The client requires an integrated e-commerce and business management platform that centralizes online and physical sales operations.

The platform will provide customers with an online shopping experience while enabling the business to manage products, branches, warehouses, employees, inventory, orders, payments, shipping, returns, and business customers through a centralized management system.

The platform will serve both individual and business customers, with additional capabilities for B2B purchases and business installment payments.

The system will initially operate within Egypt using EGP as its primary currency, while maintaining the ability to expand geographically in the future.

# 2. Business Background

## 2.1 Current Business Situation

The business currently operates through:
- Physical retail branches.
- Warehouses.
- Phone-based orders.
- Social media sales channels.

These different sales channels require centralized management to improve operational efficiency and inventory accuracy.

## 2.2 Business Opportunity

The new platform will help the business:
- Establish an online sales channel.
- Centralize sales operations.
- Manage inventory across multiple warehouses.
- Reduce manual work.
- Improve order processing.
- Provide better customer service.
- Support business-to-business sales.
- Generate useful business reports.

# 3. Business Objectives

| ID | Objective |
|---|---|
| BO-01 | Establish a professional online shopping platform. |
| BO-02 | Centralize online and physical branch sales. |
| BO-03 | Manage products and inventory across multiple warehouses. |
| BO-04 | Prevent inventory inconsistencies and overselling. |
| BO-05 | Improve customer shopping and order-tracking experiences. |
| BO-06 | Support individual and business customers. |
| BO-07 | Automate order, payment, and notification processes. |
| BO-08 | Provide flexible employee access management. |
| BO-09 | Improve business reporting and operational visibility. |
| BO-10 | Support future business expansion. |

# 4. Project Scope

## 4.1 In Scope

The project includes:

1. Customer E-commerce Website.
2. Admin Dashboard.
3. Employee Management.
4. Permission-Based Access Management.
5. Permission Templates.
6. Product and Category Management.
7. Product Search and Filtering.
8. Smart PC Builder.
9. Shopping Cart and Checkout.
10. Order Management.
11. Physical Branch Sales.
12. Multi-Warehouse Inventory Management.
13. Payment Integration with Paymob.
14. Shipping Integration Simulation with Bosta.
15. Promotions and Coupons.
16. Returns Management.
17. B2B Business Portal.
18. Business Installment Management.
19. Customer Support.
20. Notifications.
21. Reports and Analytics.
22. PDF Invoice Generation.
23. Arabic and English Support.

## 4.2 Out of Scope

No additional business functionality has been explicitly excluded beyond the limitations documented in this BRD.

The following limitations are confirmed:

- The initial market is Egypt only.
- The company does not manage manufacturer or distributor warranty claims.
- Individual customers cannot purchase through installment plans.
- Shipping integration with Bosta will be simulated rather than connected to a live production integration during this project.

# 5. Target Market and Business Constraints

| ID | Requirement | Description |
|---|---|---|
| MARKET-01 | Initial Market | Egypt only. |
| MARKET-02 | Currency | Egyptian Pound (EGP). |
| MARKET-03 | Languages | Arabic and English. |
| MARKET-04 | Future Expansion | The platform must be designed with future geographic expansion in mind. |
| MARKET-05 | Payment Geography | Payment requests originating from outside Egypt must be rejected. |
| MARKET-06 | Installments | Installments are available only for approved business customers. |
| MARKET-07 | Individual Payments | Individual customers cannot use installment payments. |

# 6. Stakeholders

| Stakeholder | Responsibility |
|---|---|
| Business Owner | Defines business policies and oversees operations. |
| Admin | Manages the platform and employee access. |
| Employees | Perform assigned operational tasks. |
| Individual Customers | Purchase products for personal use. |
| Business Customers | Purchase products for business purposes. |
| Warehouse Operations | Handle stock movements and inventory. |
| Branch Operations | Handle physical store sales. |
| Customer Support | Handle customer inquiries and return requests. |
| Payment Provider | Processes online payments. |
| Shipping Provider | Handles shipping-related operations. |

# 7. User Types and Access Management

## 7.1 Account Types

The platform will support three primary account types.

### 7.1.1 Customer

Customers can:

- Register and manage accounts.
- Browse products.
- Search and filter products.
- Compare products.
- Use PC Builder.
- Save favorite products.
- Manage shopping carts.
- Manage delivery addresses.
- Place orders.
- Track orders.
- Cancel eligible orders.
- Submit return requests.
- Contact customer support.
- Submit product reviews.
- View their purchase history.

Customer accounts may represent individual or business customers.

### 7.1.2 Admin

Admin has full administrative access to the platform.

Admin can:

- Manage products and categories.
- Manage customers.
- Manage employee accounts.
- Manage employee permissions.
- Create and manage permission templates.
- Manage orders.
- Manage branches.
- Manage warehouses.
- Manage inventory.
- Manage promotions.
- Manage returns.
- Manage B2B accounts.
- View financial and operational reports.
- Manage system-wide settings.

### 7.1.3 Employee

Employees are company staff members who access the system using accounts created by Admin.

Employees do not automatically receive access to all platform functions.

Their access depends on the permissions explicitly assigned to their accounts.

Employees may perform activities such as:

- Managing orders.
- Managing inventory.
- Handling physical branch sales.
- Supporting customers.
- Reviewing return requests.
- Generating invoices.
- Viewing authorized reports.

The available operations depend on the employee's assigned permissions.

## 7.2 Permission-Based Access Control

The platform will use Permission-Based Access Control instead of using predefined job roles as the primary authorization mechanism.

Each employee account will have individually assigned permissions.

Examples:

| Permission | Description |
|---|---|
| Products.View | View products. |
| Products.Create | Create products. |
| Products.Update | Update products. |
| Products.Delete | Delete products. |
| Orders.View | View orders. |
| Orders.Confirm | Confirm orders. |
| Orders.UpdateStatus | Update order status. |
| Orders.Cancel | Cancel eligible orders. |
| Inventory.View | View inventory. |
| Inventory.Adjust | Adjust stock quantities. |
| Inventory.Transfer | Transfer stock between warehouses. |
| Sales.Create | Create physical branch sales. |
| Invoices.Generate | Generate sales invoices. |
| Returns.View | View return requests. |
| Returns.Approve | Approve return requests. |
| Returns.Reject | Reject return requests. |
| Reports.View | View reports. |
| Reports.Export | Export reports. |
| Employees.Manage | Manage employee accounts. |
| Permissions.Manage | Manage employee permissions. |

The list above represents examples of business permissions and is not an exhaustive technical permission catalog.

## 7.3 Permission Templates

Admin can create reusable permission templates to simplify employee account creation.

Examples:

**Inventory Template**
- Inventory.View
- Inventory.Adjust
- Inventory.Transfer
- Products.View

**Order Management Template**
- Orders.View
- Orders.Confirm
- Orders.UpdateStatus

**Customer Support Template**
- Customers.View
- Orders.View
- Returns.View

**Branch Employee Template**
- Products.View
- Inventory.View
- Sales.Create
- Invoices.Generate

Admin can:

1. Create permission templates.
2. Edit existing templates.
3. Delete templates when appropriate.
4. Select a template when creating an employee.
5. Modify an employee's permissions independently of the selected template.

Templates are only a convenient way to group permissions. Actual employee access is determined by the permissions assigned to the employee account.

## 7.4 Access Management Rules

- Only Admin can create employee accounts.
- Only Admin can assign or modify employee permissions.
- Employees cannot grant themselves additional permissions.
- Employees cannot access operations without the required permissions.
- Admin retains full administrative access.
- Customer accounts cannot access administrative functions.

# 8. Customer E-commerce Website

## 8.1 Homepage

The homepage will include:

- Main Navigation.
- Search Bar.
- Product Categories.
- Featured Products.
- Best Sellers.
- New Arrivals.
- Special Offers.
- Gaming Builds.
- Brands.
- Recently Viewed Products.

Admin can manage homepage sections and control the order in which they appear.

## 8.2 Product Categories

The platform will initially support:

1. Processors.
2. Graphics Cards.
3. Motherboards.
4. RAM.
5. Storage.
6. Power Supplies.
7. PC Cases.
8. CPU Coolers.
9. Monitors.
10. Keyboards.
11. Mice.
12. Headsets.
13. Gaming Accessories.
14. Laptops.
15. Prebuilt PCs.

## 8.3 Product Filtering

Customers can filter products based on category-specific attributes.

Examples:

**Graphics Cards**
- GPU Model.
- VRAM.
- Memory Type.
- Brand.

**Processors**
- CPU Socket.
- Cores.
- Threads.
- Generation.

The business must be able to add and manage category-specific product attributes through the administrative interface without requiring changes to the available category structure.

## 8.4 Product Details

Each product must provide:

- Product Name.
- SKU.
- Brand.
- Category.
- Description.
- Images.
- Technical Specifications.
- Price.
- Discounted Price, when applicable.
- Available Quantity.
- Warranty Information, when supplied by the manufacturer.
- Customer Reviews.
- Related Products.

Each product must have a unique SKU.

# 9. Smart PC Builder

The platform will provide an interactive PC Builder that allows customers to create custom PC configurations.

## 9.1 Supported Components

Customers can select:

- CPU.
- Motherboard.
- RAM.
- GPU.
- Storage.
- PSU.
- PC Case.
- CPU Cooler.

## 9.2 Compatibility Validation

The system must identify incompatible components.

Example:

A motherboard supporting an LGA1700 CPU socket must not be presented as compatible with a processor requiring an AM5 socket.

The system must notify customers about compatibility issues before they add the configuration to their cart.

## 9.3 Additional Features

- Display compatible components.
- Calculate total configuration price.
- Save configurations.
- Share configurations.
- Add the entire configuration to the shopping cart.
- Display predefined PC configurations.

Estimated Power Consumption is not included as an approved mandatory requirement.

# 10. Shopping Cart and Checkout

## 10.1 Shopping Cart

Customers can:

- Add products.
- Remove products.
- Update quantities.
- View product prices.
- View subtotal.
- Apply coupon codes.
- View shipping costs.
- View the final order total.

## 10.2 Checkout

Checkout requires:

- An authenticated customer account.
- Delivery address.
- Selected payment method.
- Order review.
- Confirmation of order details.

Guest users can browse the platform and use its available shopping features, but must register or sign in before completing a purchase.

## 10.3 Payment Methods

The platform will support:

- Cash on Delivery (COD).
- Online Card Payments through Paymob.
- Installment Payments for eligible B2B customers only.

## 10.4 Checkout Business Rules

- Product availability must be validated before order confirmation.
- Payment requests originating outside Egypt must be rejected.
- The platform must prevent duplicate orders caused by payment retries.
- Failed payment attempts must not result in repeated inventory deductions.
- The final order total must include applicable discounts and shipping charges.

# 11. Payment Management

## 11.1 Paymob Integration

Paymob will be the online payment provider.

The platform must support the online payment lifecycle, including:

- Payment initiation.
- Payment confirmation.
- Payment failure.
- Payment retry.
- Payment status tracking.
- Refund processing when applicable.

## 11.2 Payment Strategy

The business requires support for different payment methods.

The payment process must support the following business methods:

- Cash on Delivery.
- Online Card Payment.
- B2B Installments.

## 11.3 Payment Rules

- A successfully completed online payment automatically confirms the payment.
- COD orders are created without an online payment transaction.
- COD orders require an employee to contact the customer and confirm the order.
- Payment retries must not create duplicate orders.
- Repeated payment notifications must not result in duplicate processing.
- Eligible online payment refunds must be handled through the refund process.

## 11.4 Payment Security and Geographic Restrictions

- Only transactions originating from Egypt are accepted.
- Payment attempts identified as originating outside Egypt must be rejected.
- Payment status must be recorded and traceable.
- Duplicate payment notifications must be handled without repeating the same financial operation.

# 12. Order Management

## 12.1 Order Statuses

The platform will support:

1. Pending.
2. Confirmed.
3. Processing.
4. Ready for Shipping.
5. Shipped.
6. Out for Delivery.
7. Delivered.
8. Cancelled.
9. Returned.

## 12.2 Order Information

Each order must contain:

- Unique Order Number.
- Customer Information.
- Products.
- Quantities.
- Product Prices.
- Discounts.
- Shipping Cost.
- Delivery Address.
- Payment Method.
- Payment Status.
- Order Status.
- Order Creation Date.

## 12.3 Order Confirmation

**Online Payments:**

A successful payment automatically confirms the order.

**Cash on Delivery:**

The order is created and inventory is updated immediately.

An employee must contact the customer to confirm the order before it proceeds through the fulfillment process.

## 12.4 Order Cancellation

Customers can cancel orders until the order reaches the Out for Delivery stage.

Once an order reaches Out for Delivery, customer cancellation through the normal cancellation process is no longer allowed.

## 12.5 Cancellation and Refund Rules

- Cancelled COD orders do not require a financial refund.
- Eligible cancelled online orders require a refund through the applicable refund process.
- Cancelled orders must return their deducted quantities to the appropriate inventory.
- Inventory must not be restored more than once for the same cancellation.

## 12.6 Order History

The system must maintain a history of order status changes and related operational activities.

Customers must be able to track their orders.

# 13. Inventory and Warehouse Management

## 13.1 Warehouse Structure

The business currently operates multiple warehouses, initially two.

The system must support adding more warehouses in the future.

Each warehouse must contain:

- Warehouse Name.
- Warehouse Location.
- Products.
- Product Quantities.

## 13.2 Inventory Operations

The system must support:

- Incoming Stock.
- Outgoing Stock.
- Warehouse Transfers.
- Damaged Stock.
- Stock Adjustments.
- Low-Stock Alerts.
- Out-of-Stock Monitoring.
- Inventory Movement Reports.

## 13.3 Inventory Quantities

The system must distinguish between:

- Total Quantity.
- Available Quantity.
- Reserved Quantity.

## 13.4 Inventory Update Rules

| Business Event | Inventory Behavior |
|---|---|
| Successful Online Payment | Update inventory. |
| COD Order Creation | Update inventory immediately. |
| Order Cancellation | Restore deducted quantities. |
| Physical Branch Sale | Deduct quantities from the selected warehouse. |
| Warehouse Transfer | Deduct from the source and add to the destination. |
| Damaged Product | Record the damaged quantity separately. |

## 13.5 Warehouse Selection for Online Orders

When fulfilling online orders, the business follows these priorities:

1. Prioritize warehouses located in Cairo.
2. If the required product is unavailable in Cairo, select the nearest warehouse to Cairo that has the required product.

The system must consider product availability when selecting the warehouse.

## 13.6 Warehouse Transfer

Employees with the appropriate permissions can transfer stock between warehouses.

Example:

Warehouse A has 10 units.

Warehouse B has 5 units.

An employee transfers 5 units from Warehouse A to Warehouse B.

After the transfer:

- Warehouse A: 5 units.
- Warehouse B: 10 units.
- Total Quantity: 15 units.

The transfer must be recorded in the inventory movement history.

## 13.7 Inventory Reports

The system must provide:

- Total Stock.
- Available Stock.
- Reserved Stock.
- Low-Stock Products.
- Out-of-Stock Products.
- Stock Movement.
- Stock Value.

# 14. Physical Branch Sales

The platform must support sales operations from physical branches.

## 14.1 Branch Employee Operations

An authorized employee working at a branch can:

- Create a physical sale.
- Select products.
- Enter quantities.
- Select the warehouse from which products are issued.
- Complete the sale.
- Generate a PDF invoice.

## 14.2 Inventory Impact

When a physical sale is completed:

- The selected warehouse inventory must be updated.
- The transaction must be recorded.
- The sale must be associated with the employee and branch responsible for it.

## 14.3 Invoice Generation

The system must generate a PDF invoice ready for printing.

The invoice must contain relevant sales information, including:

- Invoice Number.
- Branch Information.
- Employee Information.
- Products.
- Quantities.
- Prices.
- Total Amount.
- Sale Date.

# 15. Shipping Management

## 15.1 Shipping Provider

The business intends to use Bosta as its shipping provider.

For this project, the integration will be simulated through a Mock Shipping Provider.

## 15.2 Shipping Requirements

The system must simulate the shipping lifecycle, including:

- Creating a shipment.
- Receiving a shipment reference.
- Updating shipment status.
- Tracking shipment progress.
- Handling shipping-related responses.

## 15.3 Shipping Cost

Shipping costs differ depending on the customer's governorate.

The platform must calculate shipping costs based on the delivery governorate.

The business must be able to manage the shipping prices associated with different governorates.

# 16. Promotions and Coupons

The platform must support:

- Percentage Discounts.
- Fixed Amount Discounts.
- Product-Specific Discounts.
- Category-Specific Discounts.
- Coupons.
- Buy X Get Y.
- Bundle Offers.

## 16.1 Promotion Configuration

Admin can configure:

- Promotion Start Date.
- Promotion End Date.
- Maximum Usage.
- Usage Per Customer.
- Minimum Order Amount.
- Target Products.
- Target Categories.

Expired or invalid coupons must be rejected with an appropriate explanation.

# 17. Returns Management

## 17.1 Return Policy

The company provides a 15-day return period for manufacturing defects only.

The company is not responsible for returns based on reasons unrelated to manufacturing defects under this policy.

## 17.2 Return Request

Customers must submit a return request containing:

- Product.
- Quantity.
- Return Reason.
- Description of the Problem.
- Images Showing the Defect.

## 17.3 Return Approval Process

Return requests are not automatically approved.

The process requires:

1. Customer submits a return request.
2. Customer Support reviews the submitted information.
3. An employee contacts the customer.
4. The employee evaluates the reported issue.
5. The request is approved or rejected.

The system must record the decision and its relevant details.

## 17.4 Return Statuses

The platform must support statuses such as:

- Pending Review.
- Awaiting Customer Contact.
- Approved.
- Rejected.
- Completed.

## 17.5 Refund Handling

For eligible returned orders:

- COD orders do not require an online payment refund.
- Online card payments require a refund when the return is approved and financially eligible.

The return process must be traceable.

# 18. Manufacturer Warranty

The company is not responsible for managing manufacturer or distributor warranty claims.

The company's responsibility under this project is limited to its own 15-day manufacturing-defect return policy.

Manufacturer warranty information may be displayed when available, but warranty claims are handled by the manufacturer or authorized distributor.

# 19. B2B Business Portal

The platform must provide a dedicated business purchasing experience.

## 19.1 Business Registration

Business customers can:

- Register business accounts.
- Submit business information.
- Request business account approval.
- Access business purchasing features after approval.

## 19.2 B2B Features

Approved business customers can:

- Browse products.
- Purchase products in bulk.
- Submit Requests for Quotation (RFQ).
- Receive quotations from the business.
- Accept or reject quotations.
- Convert accepted quotations into orders.
- View purchase history.

## 19.3 Bulk Purchases

The system must support large purchase quantities.

Example:

A business customer requests:

- 30 Desktop PCs.
- 30 Monitors.

The business can review the request and provide a quotation.

## 19.4 Business Installments

Installment payments are available only to approved business customers.

Installment rules:

- Installments are not available to individual customers.
- The installment period is three months.
- Each monthly installment represents one-third of the total amount.

Example:

Total Order Amount: EGP 90,000.

| Installment | Amount |
|---|---:|
| Month 1 | EGP 30,000 |
| Month 2 | EGP 30,000 |
| Month 3 | EGP 30,000 |
| Total | EGP 90,000 |

The system must maintain installment schedules and payment records for eligible business orders.

# 20. Notifications and Customer Support

## 20.1 Notifications

The platform must notify customers about:

- Order Confirmed.
- Order Shipped.
- Order Out for Delivery.
- Order Delivered.
- Order Cancelled.
- Return Request Approved.
- Return Request Rejected.
- Promotions.

Notifications must be available through:

- In-App Notifications.
- Email Notifications.

## 20.2 Customer Support

The platform must provide a support system that allows customers to submit inquiries and complaints.

Customer Support employees can:

- View customer information.
- View relevant orders.
- Respond to customer inquiries.
- Handle complaints.
- Review return requests.
- Record customer contact activities.

# 21. Reports and Analytics

The platform must provide business reports covering the following areas.

## 21.1 Sales Reports

- Total Sales.
- Daily Sales.
- Monthly Sales.
- Best-Selling Products.
- Least-Selling Products.
- Average Order Value.

## 21.2 Inventory Reports

- Total Stock.
- Low-Stock Products.
- Out-of-Stock Products.
- Inventory Movement.
- Stock Value.

## 21.3 Customer Reports

- Total Customers.
- Top Customers.
- New Customers.
- Repeat Purchases.

## 21.4 Financial Reports

- Revenue.
- Refunds.
- Sales by Payment Method.
- Net Sales.

## 21.5 Report Export

Authorized employees and Admin can export available reports to:

- Excel.
- PDF.

Access to reports and exports depends on assigned permissions.

# 22. Audit History

The platform must maintain an audit history of important business operations.

Examples include:

- Employee Account Changes.
- Permission Changes.
- Product Updates.
- Inventory Adjustments.
- Warehouse Transfers.
- Order Status Changes.
- Return Decisions.
- Physical Branch Sales.

The business must be able to identify the employee responsible for recorded operations.

# 23. Non-Functional Business Requirements

| ID | Requirement | Description |
|---|---|---|
| NFR-01 | Usability | The platform must provide an easy-to-use interface. |
| NFR-02 | Responsiveness | The customer website must work across desktop, tablet, and mobile devices. |
| NFR-03 | Localization | The platform must support Arabic and English. |
| NFR-04 | Currency | The initial operating currency is EGP. |
| NFR-05 | Security | Customer and business data must be protected. |
| NFR-06 | Access Control | Employees must only access authorized operations. |
| NFR-07 | Scalability | The platform must support future business growth. |
| NFR-08 | Maintainability | The platform must allow business data and configurations to be managed without unnecessary system changes. |
| NFR-09 | Traceability | Important business operations must be recorded. |
| NFR-10 | Reliability | Critical sales, payment, and inventory operations must maintain consistent business records. |

# 24. External Integrations

| Integration | Provider | Scope |
|---|---|---|
| Online Payments | Paymob | Online card payment processing. |
| Shipping | Bosta | Simulated shipping integration. |
| Email | Email Service Provider | Transactional email notifications. |
| Document Generation | PDF Export | Invoices and reports. |

# 25. Critical Business Scenarios

## SC-01: Concurrent Orders

Two customers attempt to purchase the last available unit of a product.

Expected Business Result:

The platform must prevent selling more units than available.

## SC-02: Failed Payment

A customer attempts payment, but the transaction fails.

Expected Business Result:

The customer can retry payment without creating duplicate orders or deducting inventory repeatedly.

## SC-03: Order Cancellation

A customer cancels an eligible order before it reaches Out for Delivery.

Expected Business Result:

The order is cancelled and the deducted inventory quantity is restored.

## SC-04: Warehouse Transfer

An employee transfers five units from Warehouse A to Warehouse B.

Expected Business Result:

The source warehouse decreases by five units, the destination increases by five units, and the total inventory remains unchanged.

## SC-05: Expired Coupon

A customer attempts to use an expired coupon.

Expected Business Result:

The coupon is rejected and the customer receives an explanation.

## SC-06: PC Compatibility

A customer selects incompatible PC components.

Expected Business Result:

The platform identifies the incompatibility before the customer adds the configuration to the cart.

## SC-07: Duplicate Payment Notification

The payment provider sends the same payment notification more than once.

Expected Business Result:

The same payment operation must not be processed multiple times.

## SC-08: Physical Branch Sale

A branch employee completes a physical sale.

Expected Business Result:

The selected warehouse inventory is updated, the sale is recorded, and a printable PDF invoice is generated.

## SC-09: COD Order Confirmation

A customer places an order using Cash on Delivery.

Expected Business Result:

Inventory is updated immediately, and an employee must contact the customer to confirm the order before processing continues.

## SC-10: Shipping Cost Calculation

A customer selects a delivery address in a specific Egyptian governorate.

Expected Business Result:

The applicable shipping price for that governorate is included in the order total.

## SC-11: Business Installment Purchase

An approved business customer places an eligible installment order.

Expected Business Result:

The order has a three-month installment schedule, with one-third of the total amount assigned to each month.

## SC-12: Return Request

A customer reports a manufacturing defect within the 15-day return period.

Expected Business Result:

The customer submits the issue description and supporting images. Customer Support contacts the customer and records the approval or rejection decision.

## SC-13: Payment Outside Egypt

A payment request originates from outside Egypt.

Expected Business Result:

The payment request is rejected.

# 26. Project Deliverables

The project must deliver:

| ID | Deliverable |
|---|---|
| DEL-01 | Customer E-commerce Website |
| DEL-02 | Admin Dashboard |
| DEL-03 | Employee Management |
| DEL-04 | Permission Management |
| DEL-05 | Inventory Management Dashboard |
| DEL-06 | Order Management Dashboard |
| DEL-07 | Physical Branch Sales Management |
| DEL-08 | B2B Business Portal |
| DEL-09 | REST API |
| DEL-10 | API Documentation |
| DEL-11 | User Documentation |
| DEL-12 | Payment Integration |
| DEL-13 | Mock Shipping Integration |
| DEL-14 | Email Notifications |
| DEL-15 | Testing |
| DEL-16 | Deployment |
| DEL-17 | Source Code |

# 27. Assumptions and Constraints

1. The initial operating market is Egypt.
2. EGP is the primary currency.
3. Customers must have an account before completing an order.
4. Business customers must have approved accounts to access B2B purchasing features.
5. Installment payments are available only to approved business customers.
6. The installment period is three months.
7. Paymob is the selected online payment provider.
8. Bosta integration will be simulated in this project.
9. Shipping prices vary by governorate.
10. The company is responsible for manufacturing-defect returns within 15 days under the defined return policy.
11. Manufacturer warranty claims are outside the company's responsibility.
12. Employees receive access according to permissions assigned by Admin.
13. Permission templates are used to simplify permission assignment.
14. Physical branch sales must be associated with the warehouse from which products are issued.

# 28. Business Risks

| Risk | Business Impact |
|---|---|
| Incorrect inventory data | Overselling or unavailable products being sold. |
| Duplicate payment processing | Incorrect financial records. |
| Failed payment notifications | Orders may remain in an incorrect state. |
| Unauthorized employee access | Unauthorized business operations. |
| Incorrect warehouse selection | Increased fulfillment costs or delays. |
| Incorrect shipping prices | Financial discrepancies. |
| Unapproved return requests | Financial and operational losses. |
| Incorrect installment records | Financial tracking problems. |
| Inaccurate branch sales records | Inventory inconsistencies. |

# 29. High-Level Acceptance Criteria

The project will be considered to have satisfied its main business requirements when:

1. Customers can browse and purchase products.
2. Customers must authenticate before completing purchases.
3. The system supports individual and approved business customers.
4. Admin can manage employees and assign permissions.
5. Permission templates can be created and used.
6. Employees cannot access unauthorized operations.
7. Customers can build compatible PC configurations.
8. Customers can complete orders using supported payment methods.
9. Paymob payment operations are handled correctly.
10. Payment retries do not create duplicate orders.
11. Inventory is updated according to the defined business rules.
12. Multiple warehouses can be managed.
13. Physical branch sales update the correct warehouse.
14. Physical sales generate printable PDF invoices.
15. Warehouse selection follows the defined Cairo-first priority.
16. Shipping prices are calculated by governorate.
17. The Bosta shipping process is simulated.
18. Eligible orders can be cancelled before Out for Delivery.
19. Manufacturing-defect return requests follow the 15-day approval process.
20. Approved business customers can use three-month installments.
21. Reports can be viewed and exported by authorized users.
22. Important business operations are recorded in the audit history.
23. Payment requests originating outside Egypt are rejected.

# 30. Document Approval

| Item | Status |
|---|---|
| Business Requirements Collection | Completed |
| Initial BRD Draft | Completed |
| Stakeholder Clarifications | Completed |
| Open Business Questions | 0 Remaining |
| BRD Final Review | Pending |
| Client Approval | Pending |

**Document Status: Final Review – Pending Client Approval**

This document represents the agreed business requirements and decisions collected during the Business Analysis phase.

Any changes after approval must be evaluated and documented through a requirements change process.