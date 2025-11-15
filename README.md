## Beskrivelse
- Simpelt C#-program, der hjælper med at beslutte, om du skal gå til forelæsning baseret på svar på 3 spørgsmål.
- Det bruger en enum til at mappe positive/negative svar til værdierne 1 eller 0, summerer dem og giver råd ud fra summen.

# Hvordan det virker
- Programmet stiller 3 spørgsmål om forelæsningen, venner og opgaver.
- Svarene trimmes og parses via en enum (BooleanAliases), der mapper varianter af "ja" til 1 og "nej" til 0.
- Summen af værdierne beregnes: Hvis summen er 2 eller højere udskrives "go to class"; ellers "stay home".

# Eksempel
Is the lecture topic interesting?
ja
Does one of your friends join?
nej
Do you have problems with the assignment?
nej

Output: stay home
