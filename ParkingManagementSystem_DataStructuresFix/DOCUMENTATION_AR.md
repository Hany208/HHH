# Documentation — Parking Management System

## 1. Introduction
The Parking Management System is a Windows Forms desktop application developed using C#. It helps manage cars entering and leaving a small parking lot.

## 2. Problem
Managing a parking lot manually can cause confusion about available spaces, waiting cars, and parked vehicle information. This application organizes these operations.

## 3. Objectives
- Add cars to the parking lot.
- Assign an available parking spot.
- Add cars to a waiting queue when the parking lot is full.
- Remove cars when they leave.
- Calculate parking fees.
- Search for a car using its license plate.
- Display parking slots, waiting cars, history, and recent operations.

## 4. Object-Oriented Design
- `Car`: stores license plate, owner name, and car type.
- `ParkingSpot`: stores the spot number and the car parked in it.
- `ParkingRecord`: stores entry time, exit time, spot number, and fee.
- `ParkingManager`: controls the parking process and uses the data structures.
- `MainForm`: contains the Windows Forms user interface.

## 5. Data Structures
### Array
The `ParkingSpot[]` array stores all parking spots. Each array index represents one parking spot.

### Queue
The queue stores cars waiting for a free spot. It follows FIFO (First In, First Out).

### Stack
The stack stores recent operation messages. It follows LIFO (Last In, First Out).

### Linked List
The linked list stores all parking records. A new record is added at the end.

### Hash Table
The hash table maps a license plate to a parking spot number, allowing quick search in typical cases.

### Min Heap
The min heap stores free parking spot numbers. The smallest number is removed first, so the lowest available spot is assigned.

## 6. Main Scenarios
### Enter a car
1. The user enters the license plate, owner name, and car type.
2. The system checks whether the car is already parked or waiting.
3. If a spot is available, the heap returns the smallest spot number.
4. The car is assigned to that spot and a history record is created.
5. If no spot is available, the car joins the waiting queue.

### Exit a car
1. The user enters the license plate.
2. The hash table searches for its spot.
3. The system calculates the fee based on the time parked.
4. The spot becomes available again.
5. If cars are waiting, the first waiting car receives the freed spot.

### Search
The user enters a license plate. The hash table returns the parking spot number if the car is currently parked.

## 7. Complexity (general)
- Array access: O(1)
- Queue (linked nodes with head and tail): enqueue O(1), dequeue O(1).
- Stack push/pop in this implementation: O(1) at the end of the List.
- Linked list append: O(1) using a tail pointer; full traversal with `Items()`: O(n).
- Hash table (linear probing with deleted-slot markers): add/find/remove typically O(1), worst case O(n).
- Min heap insert/remove minimum: O(log n).

## 8. Limitations
- Data is not saved after closing the application.
- The application supports one fixed parking capacity.
- It uses a simple hourly fee.
- The application is intended for learning and demonstration.

## 9. Future Work
- Add database storage.
- Add user login.
- Add different parking prices based on vehicle type.
- Add printable parking receipts and advanced payment methods.
- Add parking reservation.

## 10. Conclusion
This project demonstrates the use of basic C#, OOP, Windows Forms, and six data structures in a practical desktop application.


## إضافة نظام التقارير

تم إنشاء `ReportManager` لتجميع بيانات `ParkingRecord` حسب الفترة المختارة (يومي/أسبوعي/شهري)، وتم إنشاء `ReportsForm` لعرض الإحصائيات والجدول والرسم البياني.

**قواعد الحساب:**
- السيارة الداخلة تُحسب حسب `EntryTime`.
- السيارة الخارجة تُحسب حسب `ExitTime`.
- الإيراد يُحسب فقط من السجلات التي تم تحصيل رسوم خروجها (`PaymentCollected = true`).
- السيارات الموجودة عند نهاية الفترة هي التي دخلت قبل نهاية الفترة ولم يكن لها وقت خروج قبل نهاية الفترة.
- بداية الأسبوع يوم الاثنين.

زر `Print / Save PDF` يفتح نافذة الطباعة؛ لاختيار ملف PDF اختر طابعة `Microsoft Print to PDF` إذا كانت متاحة على نظام Windows.

**ملاحظة:** يتم حفظ سجل العمليات وقائمة الانتظار تلقائيًا في ملف JSON محلي، وإعادة تحميلهما عند تشغيل البرنامج مرة أخرى.
