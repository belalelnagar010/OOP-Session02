# Part 01 – Theoretical Answers

## Question 1
**a) Class vs Struct**

| | Class | Struct |
|---|---|---|
| Type | Reference type (heap) | Value type (stack / inline) |
| Assignment | Copies the reference – both variables point to the same object | Copies the whole value – independent copies |
| Inheritance | Supports inheritance and polymorphism | No inheritance (only interfaces) |
| Default value | `null` | All fields zeroed (never null) |
| Parameterless ctor / field initializers | Fully supported | Limited |
| Best for | Complex entities with behavior | Small, immutable value objects (e.g. `DeliveryAddress`) |

**b) Why classes suit large applications**
- Support inheritance, abstraction and polymorphism (`Shipment` → `ExpressShipment`…), allowing code reuse and extension.
- Reference semantics: passing a big object around does not copy its data, so it is cheaper and changes are shared.
- Objects can be `null`, shared, and have a managed lifetime (garbage collected).
- Structs get expensive when large (copied on every assignment/call) and cannot be extended.

## Question 2
(The code of this question is an image in the PDF – answers assume the usual `Shipment` / `ExpressShipment : Shipment` structure.)

a) Parent (base) class: **Shipment**
b) Child (derived) class: **ExpressShipment**
c) `ExpressShipment` inherits all non-private members of `Shipment` (public/protected properties and methods such as `TrackingCode`, `Description`, `Weight`, `DeliveryFee`, `Destination`, `EstimatedCost`, `UpdateDeliveryFee()`, `PrintShipment()`). Private members exist in the object but are not accessible directly. Constructors are not inherited (they are called via `base(...)`).
d) Inheritance removes duplicated code (DRY): common logic is written once and fixed once, derived classes only add or override what is different, and it enables polymorphism (a `Shipment` variable can hold any shipment type).
