# Project Diary

## 19/11
I started with setting up a checklist for the specification. 

## 20/11 
Fick satt upp DbContext till stor del igår innan det var dags för klassmöte och allt vad det innebar. Connection strängen ligger där för tillfället, kommer behöva flytta den till appsettings.json vid ett senare tillfälle.
Jag tror vi ska börja med att ladda in mätdata idag, så har vi något att arbeta med. 
Började med att få in data från json filen men tidsstämplen är felformaterad så överväger om det är tanken, att jag missar något eller om det är lättare att ta csv filen istället...
Problemet är att jag deserializerar direkt från json till WeatherDataPoint object vilket inte funkar för json sting kan inte konverteras on the fly till DateTime, int eller double. 
Vill vi ha en två stegs deserialiserare kanske?
Okay it is working but it's crashing out on the faulty values!

## 21/11
Keep on fighting the json deserializer, gave up and tried a csv importer instead. Had it working within an hour. 

## 23/11
Started looking at the menu, I would like to get it done with an enum just to learn a bit more how to use those.
Okay, we're pausing the enum project, I have a menu and that will be good enough for now. 
I got the SQL server setup and migrations rolled out. 

## 24/11
Messy day with a lot going on. I got some stuff done, with the API setup... and tried to fix the dublicate handling but didn't succeed.

## 25/11 
Fixed the duplicate issue and added a way to clear the database. 
Trying to get the API weather up and running.

## 27/11
Had a high fever yesterday so didn't get much done, got some of the spectre console prepped and kind of setup but didn't get it to work. 
Managed that today though. I then managed to break my SQL database table, I deleted it and couldn't get it back, and couldn't be bothered to figure out how to fix it so made a new solution in VS. 
I talked to Stig and by deleting the whole database, not just the table, I got the table back and are back in the old VS solution again.

## 28/11
Started tackling the API, and it works with the appsetting.json and UserSecrets but when changing the connectionstring I do not get an error. 
Also setting up Azure. 

## 29/11
Got all my ducks in a row and wrapped it up. Still need to get the Azure duck in line but everything else is in order and ready to go. Everything seem to be working to. 
"Professionellt gränssnitt med Spectre.Console" is very open for interpretation but it is something at least. 