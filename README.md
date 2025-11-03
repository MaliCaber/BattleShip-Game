# BattleShip Game

High School Graduation Project - Classic Battleship game implementation in C# Windows Forms.

## Project Description

This is a digital version of the popular strategy game Battleship, developed as a high school graduation project. The game allows a player to compete against the computer in an attempt to sink all enemy ships before the computer sinks theirs.

## Features

- **Graphical Interface**: Intuitive Windows Forms interface with two game boards (10x10)
- **Multiple Ship Types**:
  - Carrier - 5 cells
  - Battleship - 3 cells (2 ships)
  - Destroyer - 2 cells (3 ships)
  - Patrol Boat - 1 cell (3 ships)
- **Flexible Ship Placement**: Players can place ships horizontally or vertically
- **AI Opponent**: Computer automatically places ships and fires at random positions
- **Statistics Tracking**: Hit counter and remaining ships for both players
- **Visual Indicators**: 
  - Blue - Carrier
  - Yellow - Battleship
  - Pink - Destroyer
  - Black - Patrol Boat
  - Green - Hit
  - Red - Miss

## Technologies

- **Language**: C#
- **Framework**: .NET Framework
- **UI**: Windows Forms
- **IDE**: Visual Studio

## Project Structure

```
BattleShip/
├── Form1.cs              - Main game window (game logic)
├── Form1.Designer.cs     - UI definition for main window
├── Form2.cs              - Startup window (username input)
├── Form2.Designer.cs     - UI definition for startup window
├── Program.cs            - Application entry point
└── Properties/           - Project information and resources
```

## How to Play

1. **Launch**: Run the application and enter your username
2. **Ship Placement**: 
   - Select ship type from dropdown menu
   - Choose orientation (Horizontal/Vertical)
   - Click on the grid where you want to place the ship
   - Repeat for all ships
3. **Gameplay**:
   - After placing all ships, click on enemy grid to fire
   - Green cell = hit, red cell = miss
   - Computer automatically fires after your miss
   - Goal is to sink all enemy ships first
4. **New Game**: Click "New Game" button to restart

## Game Rules

- Ships cannot overlap
- Ships must be within grid boundaries
- Cannot fire at the same cell twice
- After a hit, you continue firing
- After a miss, turn passes to opponent
- Winner is the first to sink all 9 enemy ships (total of 20 hits)

## Author

Project developed as a high school graduation project.

## License

Educational project.

---

# BattleShip - Potapanje Brodova

Maturski rad - Implementacija klasične igre Battleship u C# Windows Forms aplikaciji.

## Opis Projekta

Ovo je digitalna verzija popularne strategijske igre Battleship (Potapanje Brodova) razvijena kao maturski rad. Igra omogućava igraču da se takmiči protiv računara u pokušaju da potopi sve protivničke brodove pre nego što računar potopi njegove.

## Karakteristike

- **Grafički interfejs**: Intuitivni Windows Forms interfejs sa dva igračka polja (10x10)
- **Više tipova brodova**:
  - Carrier (Носач) - 5 polja
  - Battleship (Борбени Брод) - 3 polja (2 broda)
  - Destroyer (Разарач) - 2 polja (3 broda)
  - Patrol Boat (Патролер) - 1 polje (3 broda)
- **Flexibilno postavljanje brodova**: Igračи mogu postavljati brodove horizontalno ili vertikalno
- **AI protivnik**: Računar automatski postavlja brodove i puca na nasumične pozicije
- **Praćenje statistike**: Brojač pogodaka i preostali brodovi za oba igrača
- **Vizuelni indikatori**: 
  - Plavo - Carrier
  - Žuto - Battleship
  - Roze - Destroyer
  - Crno - Patrol Boat
  - Zeleno - Pogodak
  - Crveno - Promaš

## Tehnologije

- **Jezik**: C#
- **Framework**: .NET Framework
- **UI**: Windows Forms
- **IDE**: Visual Studio

## Struktura Projekta

```
BattleShip/
├── Form1.cs              - Glavni prozor igre (logika igre)
├── Form1.Designer.cs     - UI definicija glavnog prozora
├── Form2.cs              - Početni prozor (unos korisničkog imena)
├── Form2.Designer.cs     - UI definicija početnog prozora
├── Program.cs            - Tačka ulaza u aplikaciju
└── Properties/           - Informacije o projektu i resursi
```

## Kako Igrati

1. **Pokretanje**: Pokreni aplikaciju i unesi svoje korisničko ime
2. **Postavljanje brodova**: 
   - Izaberi tip broda iz padajućeg menija
   - Odaberi orijentaciju (Horizontalno/Vertikalno)
   - Klikni na polje gde želiš da postaviš brod
   - Ponovi za sve brodove
3. **Igra**:
   - Nakon postavljanja svih brodova, klikni na protivničko polje da pucaš
   - Zeleno polje = pogodak, crveno = promaš
   - Računar automatski puca nakon tvog promašaja
   - Cilj je prvo potopiti sve protivničke brodove
4. **Nova igra**: Klikni "New Game" dugme za restart

## Pravila Igre

- Brodovi ne mogu da se preklapaju
- Brodovi moraju biti u granicama polja
- Ne možeš pucati dva puta na isto polje
- Nakon pogotka nastavljaš da pucaš
- Nakon promašaja, red prelazi na protivnika
- Pobednik je onaj ko prvi potopi svih 9 brodova protivnika (ukupno 20 pogodaka)

## Autor

Projekat razvijen kao maturski rad.

## Licenca

Edukacioni projekat.
