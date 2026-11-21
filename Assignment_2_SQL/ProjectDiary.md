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
Keep on fighting the json deserializer
