\#DestekMasası (SupportDesk)



A console-based support ticket simulator built with \*\*C# and .NET 10\*\*.

Urgent tickets are processed first, tickets with the same priority are served in arrival order, and the last action can be undone.



\## Features 

* Add tickets with Urgent / Normal / Low priority
* Process the next ticket by priority (FIFO within the same priority)
* List waiting tickets in processing order
* Undo the last processed ticket
* Wait time statistics (average amfd longest)
* Persistent storage with JSON (queue and undo history survive restarts)



\## Screenshots

| Main Menu | Waiting Queue |

|---|---|

| !\[menu](screenshots/menü.png) | !\[queue](screenshots/queue.png) |



| Process and Undo | Statistics |

|---|---|

| !\[process](screenshots/process.png) | !\[stats](screenshots/stats.png) |



\## How it Works

| Data stucture | Used for |

|---|---|

| 'Queue<T>' | One queue per priority, first in first out |

| 'Dictionary<TicketPriority, Queue<Ticket>>' | Finding the right queue by priority |

| 'Stack<T>' | Undo history, last in first out |



No sorting algorithm is used. The order comes from choosing the right data structures.



\## Technologies

* C# / .NET 10
* Visual Sudio 2022
* Collections: 'Queue', 'Stack' , 'Dictionary', 'List'
* Modern C#: 'required' / 'init' members, records, tuples, switch expressions
* 'DateTime' / 'TimeSpan' for statistics
* 'System.Text.JSON' for persistence



\## Project Stucture

'''

SupportDesk

|-- Models

|   |-- Ticket.cs

|   |-- TicketPriority.cs

|   |-- TicketStatus.cs

|-- Services

|   |-- TicketManager.cs      # queue, undo, statistics

|   |-- TicketStorage.cs      # JSON persistence

|\_ Program.cs                 # console menü

'''



\## Installation

'''bash

git clone https://github.com/esmaarslan-dev/SupportDesk.git

cd SupportDesk/SupportDesk

dotnet run

'''

Or open the '.sln' file in Visual Studio and press \*\*F5\*\*.



\## Know Limitations

* An undone ticket returnsto the end of its priority queue, not its original position.
* Wait times include the time the program was closed, because timetamps are saved.





\## Roadmap

* \[❎] Priority queues
* \[❎] Undo with Stack 
* \[❎] Wait time statıstics
* \[❎] JSON persistence
* \[ ] Restore undome tickets to their original position
* \[ ] GUI version

&#x20;



