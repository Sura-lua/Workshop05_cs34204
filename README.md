# CS34204 — Workshop บทที่ 5

เมธอดและการจัดโครงสร้างโปรแกรม | Student Score Report | 120 นาที

## ผู้ส่งงาน
- ชื่อ-นามสกุล: สุรพัศ โพธิ์ศรีขาม
- รหัสนักศึกษา: 65040249140
- สภาพแวดล้อม: Windows 11, VS Code, .NET SDK 10.0.405 (net10.0)

## โครงสร้างโฟลเดอร์
| โฟลเดอร์ | เนื้อหา |
|---|---|
| `01_Starter` | Starter Code ตามขั้นที่ 02 |
| `02_StageCode/CP03` – `CP10` | สถานะ `Program.cs` หลังจบแต่ละขั้น (ขั้นที่ 3–10) |
| `02_StageCode/CP12` | หลังจัดโครงสร้างโปรแกรมในขั้นที่ 12 |
| `03_Completed` | โปรแกรมฉบับสมบูรณ์ (ตรงกับภาคผนวก Source Code ในคู่มือ) |
| `screenshots` | ภาพหน้าจอจากการรันจริงทุกขั้น |

ทุกโฟลเดอร์โปรเจกต์เปิดใน VS Code แล้วรัน `dotnet run` ได้ทันที ส่วน `ExpectedOutput.txt` ในแต่ละโฟลเดอร์บันทึกจากการรันจริงบนเครื่อง ขั้นที่ 11 เป็นการทดลองให้เกิด Compile Error จึงไม่มีโฟลเดอร์โค้ดแยก

## ผลลัพธ์ฉบับสมบูรณ์
```
================================
      STUDENT SCORE REPORT
================================
Student : ALEX SMITH
Scores  : 75, 82, 68, 90, 79
Count   : 5
--------------------------------
Total   : 394
Average : 78.80
Highest : 90
Lowest  : 68
--------------------------------
Passing Score : 50
Result        : PASS
================================
```

## ภาพหน้าจอการฝึกปฏิบัติ

| ขั้น | เนื้อหา | Checkpoint | ภาพหน้าจอ |
|---|---|---|---|
| 02 | Starter Code | ชื่อยังมีช่องว่างเกิน คะแนนแยกบรรทัด | ![Step 02](screenshots/step02.png) |
| 03 | `IsValidScore()` คืนค่า bool | `True` / `False` | ![Step 03](screenshots/step03.png) |
| 04 | `CalculateTotal()` / `CalculateAverage()` | `Total: 394` / `Average: 78.80` | ![Step 04](screenshots/step04.png) |
| 05 | `FindHighestScore()` / `FindLowestScore()` | `Highest: 90` / `Lowest: 68` | ![Step 05](screenshots/step05.png) |
| 06 | Method Overloading กับ `List<int>` | `List Total: 210` | ![Step 06](screenshots/step06.png) |
| 07 | Optional Parameters / Named Arguments | `PASS` / `FAIL` / `PASS` | ![Step 07](screenshots/step07.png) |
| 08 | Pass by Value กับ `ref` | `By Value: 80` / `By Reference: 85` | ![Step 08](screenshots/step08.png) |
| 09 | `out` และ `in` | `394` / `78.80` / `Score: 85` | ![Step 09](screenshots/step09.png) |
| 10 | `FormatName()` กับ String | `ALEX SMITH` | ![Step 10](screenshots/step10.png) |
| 11 | Variable Scope (ทดลองแล้วลบออก) | `error CS0103` | ![Step 11](screenshots/step11_CS0103.png) |
| 12–13 | จัดโครงสร้างและทดสอบฉบับสมบูรณ์ | 394 / 78.80 / 90 / 68 / PASS | ![Step 13](screenshots/step13_final.png) |

## ขั้นที่ 14 ทดลองเพิ่มเติม

| กรณี | คะแนน | ผลที่คาดหวัง | ผลจริง | ภาพหน้าจอ |
|---|---|---|---|---|
| 1 | `75, 82, 68, 90, 79` | 78.80 / PASS | 78.80 / PASS | ![Case 1](screenshots/step13_final.png) |
| 2 | `40, 45, 48` | 44.33 / FAIL | 44.33 / FAIL | ![Case 2](screenshots/step14_case2.png) |
| 3 | `50, 50, 50` | 50.00 / PASS | 50.00 / PASS | ![Case 3](screenshots/step14_case3.png) |
| 4 | `0, 100` | 50.00 / PASS | 50.00 / PASS | ![Case 4](screenshots/step14_case4.png) |
| 5 | `75, 120, 80` | Invalid score data. | Invalid score data. | ![Case 5](screenshots/step14_case5.png) |
| 6 | `-1, 75, 80` | Invalid score data. | Invalid score data. | ![Case 6](screenshots/step14_case6.png) |
| 7 | `new int[0]` | Invalid score data. | Invalid score data. | ![Case 7](screenshots/step14_case7.png) |
| เกณฑ์ผ่าน | `passingScore: 80` | 78.80 / FAIL | 78.80 / FAIL | ![Passing 80](screenshots/step14_passing80.png) |

## คำถามทบทวน (ขั้นที่ 14)
1. **เหตุใด `CalculateAverage()` จึงส่ง double กลับ?**
   ค่าเฉลี่ยมักมีเศษทศนิยม เช่น 394 ÷ 5 = 78.8 ถ้าส่งกลับเป็น int จะเสียเศษ จึงแปลง `total` เป็น double ก่อนหาร (`(double)total / scores.Length`) เพื่อไม่ให้เกิดการหารจำนวนเต็ม แล้วจัดรูปแบบด้วย `F2` ตอนแสดงผล
2. **เหตุใด `ValidateScores()` จึงเรียก `IsValidScore()`?**
   `IsValidScore()` ตรวจคะแนนหนึ่งค่าว่าอยู่ในช่วง 0–100 อยู่แล้ว `ValidateScores()` จึงนำมาใช้ซ้ำกับทุกค่าใน Array โดยไม่ต้องเขียนเงื่อนไขซ้ำ ถ้าจะเปลี่ยนช่วงคะแนนก็แก้ที่เดียว และ `ValidateScores()` ยังตรวจ Array ว่างก่อน เพื่อป้องกัน `IndexOutOfRangeException` ใน `FindHighestScore()` และ `FindLowestScore()`
3. **เหตุใด `Main()` จึงไม่ต้องมีลูปคำนวณคะแนนอีก?**
   งานคำนวณแยกไปอยู่ในเมธอดที่ทำหน้าที่เฉพาะแล้ว (`CalculateTotal`, `CalculateAverage`, `FindHighestScore`, `FindLowestScore`, `GetResult`) และ `DisplayReport()` เป็นผู้เรียกใช้เมธอดเหล่านี้ `Main()` จึงเหลือหน้าที่ควบคุมลำดับการทำงาน คือแสดงหัวข้อ ตรวจข้อมูล จัดรูปแบบชื่อ และสั่งแสดงรายงาน โค้ดจึงอ่านง่ายและแก้ไขเฉพาะส่วนได้

## เส้นทางการเรียกใช้เมธอด
```
Main()             → ShowTitle(), ValidateScores(), FormatName(), DisplayReport()
ValidateScores()   → IsValidScore()
DisplayReport()    → CalculateTotal(), CalculateAverage(), FindHighestScore(), FindLowestScore(), GetResult()
CalculateAverage() → CalculateTotal()
```
