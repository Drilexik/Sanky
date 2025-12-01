# 🎅 Catch the Presents! 🎁

**Interaktivní vánoční konzolová hra v C#**

---

## 🎄 Popis Hry

**Catch the Presents!** je rychlá a zábavná konzolová arkáda s vánoční tematikou napsaná v C#. Ovládáš Santu (🎅) a tvým cílem je chytat padající **dárky** (🎁) a vyhýbat se **uhlí** (⚫), než dopadnou na zem.

Hra obsahuje blikající vánoční osvětlení po okrajích konzole a efekt padajícího sněhu v pozadí.

### Vítězný Cíl
* **Cíl:** Dosáhnout **120 bodů** a zachránit tak Vánoce!

---

## 🕹️ Jak Hrát

1.  Spusť zkompilovanou aplikaci v konzoli.
2.  **Pohyb:** Použij **šipky vlevo** ($\leftarrow$) a **šipky vpravo** ($\rightarrow$) pro pohyb Santy na spodní řádku. Pohyb je plynulý a okamžitý.

### Bodování
| Objekt | Akce | Body | Popis |
| :--- | :--- | :--- | :--- |
| 🎁 Dárek | Chyceno | **+10** | Zvyšuje skóre. |
| ⚫ Uhlí | Chyceno | **-5** | Snižuje skóre (vyhni se!). |
| 🎁 Dárek | Minuto | **-2** | Malá penalizace za minutý dárek. |

**Konec Hry:** Hra končí, pokud dosáhneš cílového skóre (120 bodů) nebo pokud tvoje skóre klesne pod nulu (prohra).

---

## 🛠️ Požadavky a Spuštění

Tento projekt je napsán v jazyce C# a vyžaduje:

* **Runtime:** .NET Core (doporučeno .NET 6.0 nebo novější)
* **Prostředí:** Standardní Windows nebo Linux konzole (pro správné zobrazení Emoji je doporučeno Windows Terminal, PowerShell nebo moderní Linux terminál s podporou UTF-8).

### Kompilace
```bash
# Naklonuj repozitář
git clone [TVŮJ_REPOZITÁŘ]
cd [TVŮJ_ADRESÁŘ_PROJEKTU]

# Spusť build
dotnet build

# Spusť aplikaci
dotnet run
