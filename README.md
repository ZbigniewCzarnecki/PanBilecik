# PanBilecik
Platforma z biletami na wydarzenia kulturalne

## H3 - Organizator dodaje wydarzenie

Formularz dodawania wydarzenia znajduje sie pod adresem `/events/add`
oraz w menu nawigacyjnym aplikacji.

Formularz sprawdza wymagane pola, date, cene i liczbe biletow.
Wydarzenia sa przechowywane w pamieci aplikacji.

Dostep do zapisanych wydarzen dla H1 zapewnia EventStore.GetAll().
