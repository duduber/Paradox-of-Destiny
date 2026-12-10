using UnityEngine;

public class LanguageManager : MonoBehaviour
{
    public static LanguageManager Instance;

    public enum Idioma
    {
        //Suporta 11 idiomas
        PortuguesPT,
        PortuguesBR,
        Espanhol,
        Ingles,
        Alemao,
        Frances,
        Grego,
        Polaco,
        Russo,
        Japones,
        Chines
    }

    public Idioma idiomaAtual = Idioma.PortuguesPT;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            // Aplica logo o idioma guardado
            if (PreferencesManager.Instance != null)
                CarregarIdiomaDoSave(PreferencesManager.Instance.preferences.idioma);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void AlternarIdioma()
    {
        idiomaAtual = (Idioma)(((int)idiomaAtual + 1) % System.Enum.GetValues(typeof(Idioma)).Length);

        // Atualiza no ficheiro de preferências
        if (PreferencesManager.Instance != null)
        {
            PreferencesManager.Instance.preferences.idioma = ObterSiglaIdioma();
            PreferencesManager.Instance.SavePreferences();
        }

        Debug.Log("Idioma trocado para: " + idiomaAtual);
    }



    public void CarregarIdiomaDoSave(string sigla)
    {
        if (System.Enum.TryParse(sigla, true, out Idioma resultado))
            idiomaAtual = resultado;
        else
            idiomaAtual = Idioma.PortuguesPT;
    }



    public string ObterSiglaIdioma()
    {
        return idiomaAtual.ToString().ToUpper(); // Ex: "PORTUGUESPT", "FRANCES"
    }



    public string Traduzir(string chave)
    {
        switch (idiomaAtual)
        {
            case Idioma.PortuguesBR:
                if (chave == "GAVETAS_FECHADAS") return "Essas gavetas não podem ser abertas.";
                if (chave == "FALA_CAMA") return "\"Acabei de me levantar da cama... ou já tinha feito isso?\"";
                if (chave == "FALA_JANELA") return "\"Está embaçado, não consigo ver lá fora.\"";
                if (chave == "FALA_PLANTA") return "\"Que planta bonitiha.\"";
                if (chave == "FALA_CASA") return "\"Minha casa.\"";
                if (chave == "FALA_CORREDOR") return "\"Que corredor bonito.\"";
                if (chave == "FALA_EU") return "\"Eu? Não! Ele?!\"";
                if (chave == "FALA_SIR") return "\"Sir...\"";
                if (chave == "FALA_EMPODERADO") return "\"Ele parecia muito empoderado nessa pintura.\"";
                if (chave == "FALA_AZUL") return "\"Por que o Sir ??? está de azul?\"";
                if (chave == "FALA_REPETIDA") return "\"Olhando de novo para a mesma pintura.\"";
                if (chave == "FALA_CORREDOR_LOOP") return "\"Eu estava nesse corredor agora há pouco... o que fui fazer lá?\"";
                if (chave == "PORTA_CHAVE") return "Essa porta só pode ser aberta com a chave correta.";
                if (chave == "PRECISA_CHAVE") return "É necessária a chave correta.";
                if (chave == "PUZZLE_INCOMPLETO") return "Faltam peças.";
                if (chave == "FALA_ESPELHO") return "\"Não posso olhar para o espelho agora, me dá dor de cabeça.\"";
                if (chave == "ARMARIO_FORCA") return "Este armário só pode ser aberto à força.";
                if (chave == "BEM_VINDO") return "Bem-vindo.";
                if (chave == "USE_SETAS") return "Use as setas para mover sua visão.";
                if (chave == "PUZZLE_TILE_DICA") return "Clique nos azulejos para resolver o quebra-cabeça.";
                if (chave == "MENSAGEM_ERRO_DEBUG") return "Se você está lendo isso, encontrou um bug. Por favor, reporte.";

                //Inventário
                if (chave == "INVENTARIO_CHEIO") return "Inventário cheio!";
                if (chave == "ITEM_OBTIDO") return "Obtido:";
                if (chave == "ChaveA") return "Chave";
                if (chave == "ChaveB") return "Chave";
                if (chave == "PeDeCabra") return "Pé de Cabra";
                if (chave == "Veste") return "Roupa";
                if (chave == "Coroa") return "Coroa";
                if (chave == "ChaveP") return "Chave";
                if (chave == "Quadro") return "Quadro";
                if (chave == "Quadro1") return "Quadro";
                if (chave == "Quadro2") return "Quadro";
                if (chave == "Quadro3") return "Quadro";
                if (chave == "Quadro4") return "Quadro";
                if (chave == "Quadro5") return "Quadro";
                if (chave == "Quadro6") return "Quadro";
                if (chave == "Quadro7") return "Quadro";
                if (chave == "Quadro8") return "Quadro";
                if (chave == "Quadro9") return "Quadro";
                if (chave == "Quadro10") return "Quadro";
                if (chave == "Quadro11") return "Quadro";
                if (chave == "Quadro12") return "Quadro";
                if (chave == "Papel1") return "Pedaço de Papel";
                if (chave == "Papel2") return "Pedaço de Papel";
                if (chave == "Papel3") return "Pedaço de Papel";
                if (chave == "Papel4") return "Pedaço de Papel";

                //Menu
                if (chave == "MENU_CONTINUAR") return "Continuar";
                if (chave == "MENU_RESOLUCAO") return "Resolução";
                if (chave == "MENU_SAIR_DO_JOGO") return "Sair do jogo";
                if (chave == "NOME_DO_JOGO") return "Paradoxo do destino";
                if (chave == "MUSICA_LIGADA") return "Música Ligada";
                if (chave == "MUSICA_DESLIGADA") return "Música Desligada";
                if (chave == "MENU_RESET_SAVE") return "Recomeçar o jogo";
                break;


            case Idioma.Ingles:
                if (chave == "GAVETAS_FECHADAS") return "These drawers cannot be opened.";
                if (chave == "FALA_CAMA") return "\"I just got up from bed... or did I?\"";
                if (chave == "FALA_JANELA") return "\"It's blurry, I can't see outside.\"";
                if (chave == "FALA_PLANTA") return "\"What a lovely plant.\"";
                if (chave == "FALA_CASA") return "\"My house.\"";
                if (chave == "FALA_CORREDOR") return "\"What a beautiful hallway.\"";
                if (chave == "FALA_EU") return "\"Me? No! Him?!\"";
                if (chave == "FALA_SIR") return "\"Sir...\"";
                if (chave == "FALA_EMPODERADO") return "\"He looked very empowered in this painting.\"";
                if (chave == "FALA_AZUL") return "\"Why is Sir ??? painted in blue?\"";
                if (chave == "FALA_REPETIDA") return "\"Staring at the same painting again.\"";
                if (chave == "FALA_CORREDOR_LOOP") return "\"I was just here, what was I doing there?\"";
                if (chave == "PORTA_CHAVE") return "This door can only be opened with the correct key.";
                if (chave == "PRECISA_CHAVE") return "The correct key is required.";
                if (chave == "PUZZLE_INCOMPLETO") return "Some pieces are missing.";
                if (chave == "FALA_ESPELHO") return "\"I can't look at the mirror right now, it gives me a headache.\"";
                if (chave == "ARMARIO_FORCA") return "This wardrobe can only be opened by force.";
                if (chave == "BEM_VINDO") return "Welcome.";
                if (chave == "USE_SETAS") return "Use the arrows to move your view.";
                if (chave == "PUZZLE_TILE_DICA") return "Click the tiles to solve the puzzle.";
                if (chave == "MENSAGEM_ERRO_DEBUG") return "If you're reading this, you've found a bug. Please report it.";

                //Inventário
                if (chave == "INVENTARIO_CHEIO") return "Inventory full!";
                if (chave == "ITEM_OBTIDO") return "Obtained:";
                if (chave == "ChaveA") return "Key";
                if (chave == "ChaveB") return "Key";
                if (chave == "PeDeCabra") return "Crowbar";
                if (chave == "Veste") return "Clothes";
                if (chave == "Coroa") return "Crown";
                if (chave == "ChaveP") return "Key";
                if (chave == "Quadro") return "Painting";
                if (chave == "Quadro1") return "Painting";
                if (chave == "Quadro2") return "Painting";
                if (chave == "Quadro3") return "Painting";
                if (chave == "Quadro4") return "Painting";
                if (chave == "Quadro5") return "Painting";
                if (chave == "Quadro6") return "Painting";
                if (chave == "Quadro7") return "Painting";
                if (chave == "Quadro8") return "Painting";
                if (chave == "Quadro9") return "Painting";
                if (chave == "Quadro10") return "Painting";
                if (chave == "Quadro11") return "Painting";
                if (chave == "Quadro12") return "Painting";
                if (chave == "Papel1") return "Piece of Paper";
                if (chave == "Papel2") return "Piece of Paper";
                if (chave == "Papel3") return "Piece of Paper";
                if (chave == "Papel4") return "Piece of Paper";

                //Menu
                if (chave == "MENU_CONTINUAR") return "Continue";
                if (chave == "MENU_RESOLUCAO") return "Resolution";
                if (chave == "MENU_SAIR_DO_JOGO") return "Exit game";
                if (chave == "NOME_DO_JOGO") return "Paradox of destiny";
                if (chave == "MUSICA_LIGADA") return "Music On";
                if (chave == "MUSICA_DESLIGADA") return "Music Off";
                if (chave == "MENU_RESET_SAVE") return "Restart Game";
                break;


            case Idioma.Espanhol:
                if (chave == "GAVETAS_FECHADAS") return "Estos cajones no se pueden abrir.";
                if (chave == "FALA_CAMA") return "\"Acabo de levantarme de la cama... ¿o ya lo había hecho?\"";
                if (chave == "FALA_JANELA") return "\"Está borroso, no puedo ver afuera.\"";
                if (chave == "FALA_PLANTA") return "\"Qué planta tan bonita.\"";
                if (chave == "FALA_CASA") return "\"Mi casa.\"";
                if (chave == "FALA_CORREDOR") return "\"Qué pasillo tan bonito.\"";
                if (chave == "FALA_EU") return "\"¿Yo? ¡No! ¿Él?!\"";
                if (chave == "FALA_SIR") return "\"Sir...\"";
                if (chave == "FALA_EMPODERADO") return "\"Parecía muy empoderado en este cuadro.\"";
                if (chave == "FALA_AZUL") return "\"¿Por qué Sir ??? está en azul?\"";
                if (chave == "FALA_REPETIDA") return "\"Mirando la misma pintura otra vez.\"";
                if (chave == "FALA_CORREDOR_LOOP") return "\"Hace poco estuve aquí, ¿qué vine a hacer?\"";
                if (chave == "PORTA_CHAVE") return "Esta puerta solo se puede abrir con la llave correcta.";
                if (chave == "PRECISA_CHAVE") return "Se necesita la llave correcta.";
                if (chave == "PUZZLE_INCOMPLETO") return "Faltan piezas.";
                if (chave == "FALA_ESPELHO") return "\"No puedo mirar al espejo ahora, me duele la cabeza.\"";
                if (chave == "ARMARIO_FORCA") return "Este armario solo se puede abrir a la fuerza.";
                if (chave == "BEM_VINDO") return "Bienvenido.";
                if (chave == "USE_SETAS") return "Usa las flechas para mover tu vista.";
                if (chave == "PUZZLE_TILE_DICA") return "Haz clic en los azulejos para resolver el rompecabezas.";
                if (chave == "MENSAGEM_ERRO_DEBUG") return "Si estás leyendo esto, has encontrado un error. Por favor, repórtalo.";

                //inventario
                if (chave == "INVENTARIO_CHEIO") return "¡Inventario lleno!";
                if (chave == "ITEM_OBTIDO") return "Obtenido:";
                if (chave == "ChaveA") return "Llave";
                if (chave == "ChaveB") return "Llave";
                if (chave == "PeDeCabra") return "Palanca";
                if (chave == "Veste") return "Ropa";
                if (chave == "Coroa") return "Corona";
                if (chave == "ChaveP") return "Llave";
                if (chave == "Quadro") return "Cuadro";
                if (chave == "Quadro1") return "Cuadro";
                if (chave == "Quadro2") return "Cuadro";
                if (chave == "Quadro3") return "Cuadro";
                if (chave == "Quadro4") return "Cuadro";
                if (chave == "Quadro5") return "Cuadro";
                if (chave == "Quadro6") return "Cuadro";
                if (chave == "Quadro7") return "Cuadro";
                if (chave == "Quadro8") return "Cuadro";
                if (chave == "Quadro9") return "Cuadro";
                if (chave == "Quadro10") return "Cuadro";
                if (chave == "Quadro11") return "Cuadro";
                if (chave == "Quadro12") return "Cuadro";
                if (chave == "Papel1") return "Papel";
                if (chave == "Papel2") return "Papel";
                if (chave == "Papel3") return "Papel";
                if (chave == "Papel4") return "Papel";

                //Menu
                if (chave == "MENU_CONTINUAR") return "Continuar";
                if (chave == "MENU_RESOLUCAO") return "Resolución";
                if (chave == "MENU_SAIR_DO_JOGO") return "Salir del juego";
                if (chave == "NOME_DO_JOGO") return "Paradoja del destino";
                if (chave == "MUSICA_LIGADA") return "Música Encendida";
                if (chave == "MUSICA_DESLIGADA") return "Música Apagada";
                if (chave == "MENU_RESET_SAVE") return "Reiniciar el juego";
                break;

            case Idioma.Alemao:
                if (chave == "GAVETAS_FECHADAS") return "Diese Schubladen lassen sich nicht öffnen.";
                if (chave == "FALA_CAMA") return "\"Ich bin gerade erst aufgestanden... oder doch nicht?\"";
                if (chave == "FALA_JANELA") return "\"Es ist verschwommen, ich kann draußen nichts sehen.\"";
                if (chave == "FALA_PLANTA") return "\"Was für eine schöne Pflanze.\"";
                if (chave == "FALA_CASA") return "\"Mein Haus.\"";
                if (chave == "FALA_CORREDOR") return "\"Was für ein schöner Flur.\"";
                if (chave == "FALA_EU") return "\"Ich? Nein! Er?!\"";
                if (chave == "FALA_SIR") return "\"Sir...\"";
                if (chave == "FALA_EMPODERADO") return "\"Er sah sehr mächtig auf diesem Gemälde aus.\"";
                if (chave == "FALA_AZUL") return "\"Warum ist Sir ??? in Blau gemalt?\"";
                if (chave == "FALA_REPETIDA") return "\"Schon wieder dieses Gemälde ansehen.\"";
                if (chave == "FALA_CORREDOR_LOOP") return "\"Ich war gerade noch in diesem Flur... warum bin ich zurückgekommen?\"";
                if (chave == "PORTA_CHAVE") return "Diese Tür kann nur mit dem richtigen Schlüssel geöffnet werden.";
                if (chave == "PRECISA_CHAVE") return "Der richtige Schlüssel wird benötigt.";
                if (chave == "PUZZLE_INCOMPLETO") return "Teile fehlen.";
                if (chave == "FALA_ESPELHO") return "\"Ich kann jetzt nicht in den Spiegel schauen, ich bekomme Kopfschmerzen.\"";
                if (chave == "ARMARIO_FORCA") return "Dieser Schrank kann nur mit Gewalt geöffnet werden.";
                if (chave == "BEM_VINDO") return "Willkommen.";
                if (chave == "USE_SETAS") return "Benutze die Pfeile, um deine Sicht zu bewegen.";
                if (chave == "PUZZLE_TILE_DICA") return "Klicke auf die Kacheln, um das Puzzle zu lösen.";
                if (chave == "MENSAGEM_ERRO_DEBUG") return "Wenn du das liest, hast du einen Bug gefunden. Bitte melde ihn.";

                //Inventário
                if (chave == "INVENTARIO_CHEIO") return "Inventar voll!";
                if (chave == "ITEM_OBTIDO") return "Erhalten:";
                if (chave == "ChaveA") return "Schlüssel";
                if (chave == "ChaveB") return "Schlüssel";
                if (chave == "PeDeCabra") return "Brechstange";
                if (chave == "Veste") return "Kleidung";
                if (chave == "Coroa") return "Krone";
                if (chave == "ChaveP") return "Schlüssel";
                if (chave == "Quadro") return "Gemälde";
                if (chave == "Quadro1") return "Gemälde";
                if (chave == "Quadro2") return "Gemälde";
                if (chave == "Quadro3") return "Gemälde";
                if (chave == "Quadro4") return "Gemälde";
                if (chave == "Quadro5") return "Gemälde";
                if (chave == "Quadro6") return "Gemälde";
                if (chave == "Quadro7") return "Gemälde";
                if (chave == "Quadro8") return "Gemälde";
                if (chave == "Quadro9") return "Gemälde";
                if (chave == "Quadro10") return "Gemälde";
                if (chave == "Quadro11") return "Gemälde";
                if (chave == "Quadro12") return "Gemälde";
                if (chave == "Papel1") return "Papierstück";
                if (chave == "Papel2") return "Papierstück";
                if (chave == "Papel3") return "Papierstück";
                if (chave == "Papel4") return "Papierstück";

                //Menu
                if (chave == "MENU_CONTINUAR") return "Fortsetzen";
                if (chave == "MENU_RESOLUCAO") return "Auflösung";
                if (chave == "MENU_SAIR_DO_JOGO") return "Spiel verlassen";
                if (chave == "NOME_DO_JOGO") return "Paradox des Schicksals";
                if (chave == "MUSICA_LIGADA") return "Musik An";
                if (chave == "MUSICA_DESLIGADA") return "Musik Aus";
                if (chave == "MENU_RESET_SAVE") return "Spiel neu starten";
                break;

            case Idioma.Frances:
                if (chave == "GAVETAS_FECHADAS") return "Ces tiroirs ne peuvent pas être ouverts.";
                if (chave == "FALA_CAMA") return "\"Je viens de me lever... ou l'avais-je déjà fait ?\"";
                if (chave == "FALA_JANELA") return "\"C'est flou, je ne vois rien dehors.\"";
                if (chave == "FALA_PLANTA") return "\"Quelle jolie plante.\"";
                if (chave == "FALA_CASA") return "\"Ma maison.\"";
                if (chave == "FALA_CORREDOR") return "\"Quel beau couloir.\"";
                if (chave == "FALA_EU") return "\"Moi ? Non ! Lui ?!\"";
                if (chave == "FALA_SIR") return "\"Monsieur...\"";
                if (chave == "FALA_EMPODERADO") return "\"Il avait l'air très puissant sur cette peinture.\"";
                if (chave == "FALA_AZUL") return "\"Pourquoi Sir ??? est-il en bleu ?\"";
                if (chave == "FALA_REPETIDA") return "\"Encore en train de regarder la même peinture.\"";
                if (chave == "FALA_CORREDOR_LOOP") return "\"J'étais dans ce couloir il y a peu... pourquoi y suis-je retourné ?\"";
                if (chave == "PORTA_CHAVE") return "Cette porte ne peut être ouverte qu'avec la clé correcte.";
                if (chave == "PRECISA_CHAVE") return "La clé correcte est nécessaire.";
                if (chave == "PUZZLE_INCOMPLETO") return "Des pièces manquent.";
                if (chave == "FALA_ESPELHO") return "\"Je ne peux pas regarder dans le miroir maintenant, ça me donne mal à la tête.\"";
                if (chave == "ARMARIO_FORCA") return "Cette armoire ne peut être ouverte que par la force.";
                if (chave == "PUZZLE_TILE_DICA") return "Cliquez sur les tuiles pour résoudre le puzzle.";
                if (chave == "MENSAGEM_ERRO_DEBUG") return "Si vous lisez ceci, vous avez trouvé un bug. Veuillez le signaler.";

                //Inventário
                if (chave == "INVENTARIO_CHEIO") return "Inventaire plein !";
                if (chave == "ITEM_OBTIDO") return "Obtenu :";
                if (chave == "ChaveA") return "Clé";
                if (chave == "ChaveB") return "Clé";
                if (chave == "PeDeCabra") return "Pied-de-biche";
                if (chave == "Veste") return "Vêtement";
                if (chave == "Coroa") return "Couronne";
                if (chave == "ChaveP") return "Clé";
                if (chave == "Quadro") return "Peinture";
                if (chave == "Quadro1") return "Peinture";
                if (chave == "Quadro2") return "Peinture";
                if (chave == "Quadro3") return "Peinture";
                if (chave == "Quadro4") return "Peinture";
                if (chave == "Quadro5") return "Peinture";
                if (chave == "Quadro6") return "Peinture";
                if (chave == "Quadro7") return "Peinture";
                if (chave == "Quadro8") return "Peinture";
                if (chave == "Quadro9") return "Peinture";
                if (chave == "Quadro10") return "Peinture";
                if (chave == "Quadro11") return "Peinture";
                if (chave == "Quadro12") return "Peinture";
                if (chave == "Papel1") return "Morceau de papier";
                if (chave == "Papel2") return "Morceau de papier";
                if (chave == "Papel3") return "Morceau de papier";
                if (chave == "Papel4") return "Morceau de papier";

                //Menu
                if (chave == "MENU_CONTINUAR") return "Continuer";
                if (chave == "MENU_RESOLUCAO") return "Résolution";
                if (chave == "MENU_SAIR_DO_JOGO") return "Quitter le jeu";
                if (chave == "NOME_DO_JOGO") return "Paradoxe du destin";
                if (chave == "MUSICA_LIGADA") return "Musique Allumée";
                if (chave == "MUSICA_DESLIGADA") return "Musique Éteinte";
                if (chave == "MENU_RESET_SAVE") return "Redémarrer le jeu";
                break;


            case Idioma.Polaco:
                if (chave == "GAVETAS_FECHADAS") return "Te szuflady nie mogą być otwarte.";
                if (chave == "FALA_CAMA") return "\"Właśnie wstałem z łóżka… czy na pewno?\"";
                if (chave == "FALA_JANELA") return "\"Jest zamglone, nic nie widzę na zewnątrz.\"";
                if (chave == "FALA_PLANTA") return "\"Jaka piękna roślina.\"";
                if (chave == "FALA_CASA") return "\"Mój dom.\"";
                if (chave == "FALA_CORREDOR") return "\"Jaki piękny korytarz.\"";
                if (chave == "FALA_EU") return "\"Ja? Nie! On?!\"";
                if (chave == "FALA_SIR") return "\"Sir...\"";
                if (chave == "FALA_EMPODERADO") return "\"Na tym obrazie wyglądał bardzo potężnie.\"";
                if (chave == "FALA_AZUL") return "\"Dlaczego Sir ??? jest niebieski?\"";
                if (chave == "FALA_REPETIDA") return "\"Znowu patrzę na ten sam obraz.\"";
                if (chave == "FALA_CORREDOR_LOOP") return "\"Dopiero co byłem w tym korytarzu… po co wróciłem?\"";
                if (chave == "PORTA_CHAVE") return "Tylko odpowiednim kluczem można otworzyć te drzwi.";
                if (chave == "PRECISA_CHAVE") return "Wymagany jest odpowiedni klucz.";
                if (chave == "PUZZLE_INCOMPLETO") return "Brakuje części.";
                if (chave == "FALA_ESPELHO") return "\"Nie mogę teraz patrzeć w lustro, boli mnie głowa.\"";
                if (chave == "ARMARIO_FORCA") return "Tę szafę można otworzyć tylko siłą.";
                if (chave == "BEM_VINDO") return "Bienvenue.";
                if (chave == "USE_SETAS") return "Utilisez les flèches pour déplacer votre vue.";
                if (chave == "BEM_VINDO") return "Witamy.";
                if (chave == "USE_SETAS") return "Użyj strzałek, aby przesunąć widok.";
                if (chave == "PUZZLE_TILE_DICA") return "Kliknij kafelki, aby rozwiązać zagadkę.";
                if (chave == "MENSAGEM_ERRO_DEBUG") return "Jeśli to czytasz, znalazłeś błąd. Proszę zgłoś go.";

                //Inventário
                if (chave == "INVENTARIO_CHEIO") return "Pełny ekwipunek!";
                if (chave == "ITEM_OBTIDO") return "Otrzymano:";
                if (chave == "ChaveA") return "Klucz";
                if (chave == "ChaveB") return "Klucz";
                if (chave == "PeDeCabra") return "Łom";
                if (chave == "Veste") return "Ubranie";
                if (chave == "Coroa") return "Korona";
                if (chave == "ChaveP") return "Klucz";
                if (chave == "Quadro") return "Obraz";
                if (chave == "Quadro1") return "Obraz";
                if (chave == "Quadro2") return "Obraz";
                if (chave == "Quadro3") return "Obraz";
                if (chave == "Quadro4") return "Obraz";
                if (chave == "Quadro5") return "Obraz";
                if (chave == "Quadro6") return "Obraz";
                if (chave == "Quadro7") return "Obraz";
                if (chave == "Quadro8") return "Obraz";
                if (chave == "Quadro9") return "Obraz";
                if (chave == "Quadro10") return "Obraz";
                if (chave == "Quadro11") return "Obraz";
                if (chave == "Quadro12") return "Obraz";
                if (chave == "Papel1") return "Kawałek papieru";
                if (chave == "Papel2") return "Kawałek papieru";
                if (chave == "Papel3") return "Kawałek papieru";
                if (chave == "Papel4") return "Kawałek papieru";

                //Menu
                if (chave == "MENU_CONTINUAR") return "Kontynuuj";
                if (chave == "MENU_RESOLUCAO") return "Rozdzielczość";
                if (chave == "MENU_SAIR_DO_JOGO") return "Wyjdź z gry";
                if (chave == "NOME_DO_JOGO") return "Paradoks przeznaczenia";
                if (chave == "MUSICA_LIGADA") return "Muzyka Włączona";
                if (chave == "MUSICA_DESLIGADA") return "Muzyka Wyłączona";
                if (chave == "MENU_RESET_SAVE") return "Zrestartuj grę";
                break;


            case Idioma.Russo:
                if (chave == "GAVETAS_FECHADAS") return "Эти ящики не открываются.";
                if (chave == "FALA_CAMA") return "«Я только что встал с кровати... или уже был?»";
                if (chave == "FALA_JANELA") return "«Туманно, не видно, что снаружи.»";
                if (chave == "FALA_PLANTA") return "«Какое красивое растение.»";
                if (chave == "FALA_CASA") return "«Мой дом.»";
                if (chave == "FALA_CORREDOR") return "«Какой красивый коридор.»";
                if (chave == "FALA_EU") return "«Я? Нет! Он?!»";
                if (chave == "FALA_SIR") return "«Сэр...»";
                if (chave == "FALA_EMPODERADO") return "«Он выглядел очень внушительно на этой картине.»";
                if (chave == "FALA_AZUL") return "«Почему Сэр ??? в синем?»";
                if (chave == "FALA_REPETIDA") return "«Снова смотрю на ту же картину.»";
                if (chave == "FALA_CORREDOR_LOOP") return "«Я только что был в этом коридоре... зачем я вернулся?»";
                if (chave == "PORTA_CHAVE") return "Эта дверь открывается только подходящим ключом.";
                if (chave == "PRECISA_CHAVE") return "Нужен правильный ключ.";
                if (chave == "PUZZLE_INCOMPLETO") return "Не хватает частей.";
                if (chave == "FALA_ESPELHO") return "«Я не могу смотреть в зеркало сейчас, у меня болит голова.»";
                if (chave == "ARMARIO_FORCA") return "Этот шкаф можно открыть только силой.";
                if (chave == "BEM_VINDO") return "Добро пожаловать.";
                if (chave == "USE_SETAS") return "Используйте стрелки, чтобы переместить обзор.";
                if (chave == "PUZZLE_TILE_DICA") return "Кликните по плиткам, чтобы решить головоломку.";
                if (chave == "MENSAGEM_ERRO_DEBUG") return "Если вы это читаете, значит, вы нашли баг. Пожалуйста, сообщите о нём.";

                //Inventário
                if (chave == "INVENTARIO_CHEIO") return "Инвентарь полон!";
                if (chave == "ITEM_OBTIDO") return "Получено:";
                if (chave == "ChaveA") return "Ключ";
                if (chave == "ChaveB") return "Ключ";
                if (chave == "PeDeCabra") return "Монтировка";
                if (chave == "Veste") return "Одежда";
                if (chave == "Coroa") return "Корона";
                if (chave == "ChaveP") return "Ключ";
                if (chave == "Quadro") return "Картина";
                if (chave == "Quadro1") return "Картина";
                if (chave == "Quadro2") return "Картина";
                if (chave == "Quadro3") return "Картина";
                if (chave == "Quadro4") return "Картина";
                if (chave == "Quadro5") return "Картина";
                if (chave == "Quadro6") return "Картина";
                if (chave == "Quadro7") return "Картина";
                if (chave == "Quadro8") return "Картина";
                if (chave == "Quadro9") return "Картина";
                if (chave == "Quadro10") return "Картина";
                if (chave == "Quadro11") return "Картина";
                if (chave == "Quadro12") return "Картина";
                if (chave == "Papel1") return "Лист бумаги";
                if (chave == "Papel2") return "Лист бумаги";
                if (chave == "Papel3") return "Лист бумаги";
                if (chave == "Papel4") return "Лист бумаги";

                //Menu
                if (chave == "MENU_CONTINUAR") return "Продолжить";
                if (chave == "MENU_RESOLUCAO") return "Разрешение";
                if (chave == "MENU_SAIR_DO_JOGO") return "Выйти из игры";
                if (chave == "NOME_DO_JOGO") return "Парадокс судьбы";
                if (chave == "MUSICA_LIGADA") return "Музыка Вкл";
                if (chave == "MUSICA_DESLIGADA") return "Музыка Выкл";
                if (chave == "MENU_RESET_SAVE") return "Перезапустить игру";
                break;


            case Idioma.Grego:
                if (chave == "GAVETAS_FECHADAS") return "Αυτά τα συρτάρια δεν ανοίγουν.";
                if (chave == "FALA_CAMA") return "«Μόλις σηκώθηκα από το κρεβάτι... ή μήπως όχι;»";
                if (chave == "FALA_JANELA") return "«Είναι θολό, δεν βλέπω έξω.»";
                if (chave == "FALA_PLANTA") return "«Τι όμορφο φυτό.»";
                if (chave == "FALA_CASA") return "«Το σπίτι μου.»";
                if (chave == "FALA_CORREDOR") return "«Τι όμορφος διάδρομος.»";
                if (chave == "FALA_EU") return "«Εγώ; Όχι! Αυτός;!»";
                if (chave == "FALA_SIR") return "«Κύριε...»";
                if (chave == "FALA_EMPODERADO") return "«Φαινόταν πολύ δυνατός σε αυτόν τον πίνακα.»";
                if (chave == "FALA_AZUL") return "«Γιατί ο Κύριος ??? είναι με μπλε;»";
                if (chave == "FALA_REPETIDA") return "«Κοιτάζω ξανά τον ίδιο πίνακα.»";
                if (chave == "FALA_CORREDOR_LOOP") return "«Μόλις ήμουν σε αυτόν τον διάδρομο... τι έκανα εδώ;»";
                if (chave == "PORTA_CHAVE") return "Αυτή η πόρτα ανοίγει μόνο με το σωστό κλειδί.";
                if (chave == "PRECISA_CHAVE") return "Απαιτείται το σωστό κλειδί.";
                if (chave == "PUZZLE_INCOMPLETO") return "Λείπουν κομμάτια.";
                if (chave == "FALA_ESPELHO") return "«Δεν μπορώ να κοιτάξω τον καθρέφτη τώρα, με πονάει το κεφάλι.»";
                if (chave == "ARMARIO_FORCA") return "Αυτό το ντουλάπι ανοίγει μόνο με δύναμη.";
                if (chave == "BEM_VINDO") return "Καλώς ήρθες.";
                if (chave == "USE_SETAS") return "Χρησιμοποίησε τα βέλη για να μετακινήσεις την όραση σου.";
                if (chave == "PUZZLE_TILE_DICA") return "Κάνε κλικ στα πλακίδια για να λύσεις το παζλ.";
                if (chave == "MENSAGEM_ERRO_DEBUG") return "Αν διαβάζεις αυτό, βρήκες ένα σφάλμα. Παρακαλώ αναφορά.";

                //Inventário
                if (chave == "INVENTARIO_CHEIO") return "Πλήρες απόθεμα!";
                if (chave == "ITEM_OBTIDO") return "Λήφθηκε:";
                if (chave == "ChaveA") return "Κλειδί";
                if (chave == "ChaveB") return "Κλειδί";
                if (chave == "PeDeCabra") return "Μπάρα";
                if (chave == "Veste") return "Ρούχα";
                if (chave == "Coroa") return "Στέμμα";
                if (chave == "ChaveP") return "Κλειδί";
                if (chave == "Quadro") return "Πίνακας";
                if (chave == "Quadro1") return "Πίνακας";
                if (chave == "Quadro2") return "Πίνακας";
                if (chave == "Quadro3") return "Πίνακας";
                if (chave == "Quadro4") return "Πίνακας";
                if (chave == "Quadro5") return "Πίνακας";
                if (chave == "Quadro6") return "Πίνακας";
                if (chave == "Quadro7") return "Πίνακας";
                if (chave == "Quadro8") return "Πίνακας";
                if (chave == "Quadro9") return "Πίνακας";
                if (chave == "Quadro10") return "Πίνακας";
                if (chave == "Quadro11") return "Πίνακας";
                if (chave == "Quadro12") return "Πίνακας";
                if (chave == "Papel1") return "Φύλλο χαρτί";
                if (chave == "Papel2") return "Φύλλο χαρτί";
                if (chave == "Papel3") return "Φύλλο χαρτί";
                if (chave == "Papel4") return "Φύλλο χαρτί";

                //Menu
                if (chave == "MENU_CONTINUAR") return "Συνέχισε";
                if (chave == "MENU_RESOLUCAO") return "Ανάλυση";
                if (chave == "MENU_SAIR_DO_JOGO") return "Έξοδος από το παιχνίδι";
                if (chave == "NOME_DO_JOGO") return "Παράδοξο της μοίρας";
                if (chave == "MUSICA_LIGADA") return "Μουσική Ενεργοποιημένη";
                if (chave == "MUSICA_DESLIGADA") return "Μουσική Απενεργοποιημένη";
                if (chave == "MENU_RESET_SAVE") return "Επανεκκίνηση παιχνιδιού";
                break;


            case Idioma.Japones:
                if (chave == "GAVETAS_FECHADAS") return "これらの引き出しは開けられません。";
                if (chave == "FALA_CAMA") return "「さっきベッドから起きたばかり…本当に？」";
                if (chave == "FALA_JANELA") return "「ぼやけていて外が見えない。」";
                if (chave == "FALA_PLANTA") return "「なんて綺麗な植物だ。」";
                if (chave == "FALA_CASA") return "「私の家。」";
                if (chave == "FALA_CORREDOR") return "「なんて美しい廊下だ。」";
                if (chave == "FALA_EU") return "「私？違う！彼？！」";
                if (chave == "FALA_SIR") return "「サー…」";
                if (chave == "FALA_EMPODERADO") return "「彼はこの絵の中でとても力強く見えた。」";
                if (chave == "FALA_AZUL") return "「なぜサー ??? は青いのか？」";
                if (chave == "FALA_REPETIDA") return "「また同じ絵を見ている。」";
                if (chave == "FALA_CORREDOR_LOOP") return "「さっきこの廊下にいたのに…何しに来たんだっけ？」";
                if (chave == "PORTA_CHAVE") return "このドアは正しい鍵がないと開かない。";
                if (chave == "PRECISA_CHAVE") return "正しい鍵が必要です。";
                if (chave == "PUZZLE_INCOMPLETO") return "いくつかのピースが欠けています。";
                if (chave == "FALA_ESPELHO") return "「今は鏡を見たくない、頭が痛くなる。」";
                if (chave == "ARMARIO_FORCA") return "この戸棚は力でしか開かない。";
                if (chave == "BEM_VINDO") return "ようこそ。";
                if (chave == "USE_SETAS") return "矢印キーで視点を移動します。";
                if (chave == "PUZZLE_TILE_DICA") return "パズルを解くにはタイルをクリックしてください。";
                if (chave == "MENSAGEM_ERRO_DEBUG") return "これを読んでいるなら、バグを見つけたということです。どうか報告してください。";

                //Inventário
                if (chave == "INVENTARIO_CHEIO") return "インベントリがいっぱいです！";
                if (chave == "ITEM_OBTIDO") return "入手：";
                if (chave == "ChaveA") return "鍵";
                if (chave == "ChaveB") return "鍵";
                if (chave == "PeDeCabra") return "カンナ";
                if (chave == "Veste") return "衣服";
                if (chave == "Coroa") return "王冠";
                if (chave == "ChaveP") return "鍵";
                if (chave == "Quadro") return "絵";
                if (chave == "Quadro1") return "絵";
                if (chave == "Quadro2") return "絵";
                if (chave == "Quadro3") return "絵";
                if (chave == "Quadro4") return "絵";
                if (chave == "Quadro5") return "絵";
                if (chave == "Quadro6") return "絵";
                if (chave == "Quadro7") return "絵";
                if (chave == "Quadro8") return "絵";
                if (chave == "Quadro9") return "絵";
                if (chave == "Quadro10") return "絵";
                if (chave == "Quadro11") return "絵";
                if (chave == "Quadro12") return "絵";
                if (chave == "Papel1") return "紙";
                if (chave == "Papel2") return "紙";
                if (chave == "Papel3") return "紙";
                if (chave == "Papel4") return "紙";

                //Menu
                if (chave == "MENU_CONTINUAR") return "続行";
                if (chave == "MENU_RESOLUCAO") return "解像度";
                if (chave == "MENU_SAIR_DO_JOGO") return "ゲームを終了";
                if (chave == "NOME_DO_JOGO") return "運命のパラドックス";
                if (chave == "MUSICA_LIGADA") return "音楽オン";
                if (chave == "MUSICA_DESLIGADA") return "音楽オフ";
                if (chave == "IDIOMA") return "ゲームを再起動";
                break;


            case Idioma.Chines:
                if (chave == "GAVETAS_FECHADAS") return "这些抽屉打不开。";
                if (chave == "FALA_CAMA") return "“我刚刚起床……真的起了吗？”";
                if (chave == "FALA_JANELA") return "“太模糊了，我看不到外面。”";
                if (chave == "FALA_PLANTA") return "“好漂亮的植物。”";
                if (chave == "FALA_CASA") return "“我的家。”";
                if (chave == "FALA_CORREDOR") return "“多么漂亮的走廊。”";
                if (chave == "FALA_EU") return "“我？不！是他？！”";
                if (chave == "FALA_SIR") return "“先生...”";
                if (chave == "FALA_EMPODERADO") return "“他在这幅画中看起来非常强大。”";
                if (chave == "FALA_AZUL") return "“为什么先生 ??? 是蓝色的？”";
                if (chave == "FALA_REPETIDA") return "“又在看同一幅画。”";
                if (chave == "FALA_CORREDOR_LOOP") return "“刚才还在这个走廊里……我来这干什么？”";
                if (chave == "PORTA_CHAVE") return "这扇门只有用正确的钥匙才能打开。";
                if (chave == "PRECISA_CHAVE") return "需要正确的钥匙。";
                if (chave == "PUZZLE_INCOMPLETO") return "缺少一些拼图块。";
                if (chave == "FALA_ESPELHO") return "“现在不能看镜子，会头痛。”";
                if (chave == "ARMARIO_FORCA") return "这个柜子只能用力打开。";
                if (chave == "BEM_VINDO") return "ようこそ。";
                if (chave == "USE_SETAS") return "矢印キーで視点を移動します。";
                if (chave == "BEM_VINDO") return "欢迎。";
                if (chave == "USE_SETAS") return "使用箭头键移动视角。";
                if (chave == "PUZZLE_TILE_DICA") return "点击瓷砖以解开谜题。";
                if (chave == "MENSAGEM_ERRO_DEBUG") return "如果你看到这段文字，说明你发现了一个BUG，请报告。";

                //Inventário
                if (chave == "INVENTARIO_CHEIO") return "库存已满！";
                if (chave == "ITEM_OBTIDO") return "获得：";
                if (chave == "ChaveA") return "钥匙";
                if (chave == "ChaveB") return "钥匙";
                if (chave == "PeDeCabra") return "撬棍";
                if (chave == "Veste") return "衣服";
                if (chave == "Coroa") return "皇冠";
                if (chave == "ChaveP") return "钥匙";
                if (chave == "Quadro") return "画";
                if (chave == "Quadro1") return "画";
                if (chave == "Quadro2") return "画";
                if (chave == "Quadro3") return "画";
                if (chave == "Quadro4") return "画";
                if (chave == "Quadro5") return "画";
                if (chave == "Quadro6") return "画";
                if (chave == "Quadro7") return "画";
                if (chave == "Quadro8") return "画";
                if (chave == "Quadro9") return "画";
                if (chave == "Quadro10") return "画";
                if (chave == "Quadro11") return "画";
                if (chave == "Quadro12") return "画";
                if (chave == "Papel1") return "纸";
                if (chave == "Papel2") return "纸";
                if (chave == "Papel3") return "纸";
                if (chave == "Papel4") return "纸";

                //Menu
                if (chave == "MENU_CONTINUAR") return "继续";
                if (chave == "MENU_RESOLUCAO") return "分辨率";
                if (chave == "MENU_SAIR_DO_JOGO") return "退出游戏";
                if (chave == "NOME_DO_JOGO") return "命运的悖论";
                if (chave == "MUSICA_LIGADA") return "音乐开";
                if (chave == "MUSICA_DESLIGADA") return "音乐关";
                if (chave == "MENU_RESET_SAVE") return "重新开始游戏";
                break;


            default: // Português PT
                if (chave == "GAVETAS_FECHADAS") return "Estas gavetas não podem ser abertas.";
                if (chave == "FALA_CAMA") return "\"Acabei de me levantar da cama, parece que já o tinha feito...\"";
                if (chave == "FALA_JANELA") return "\"Está turvo, não consigo ver lá fora.\"";
                if (chave == "FALA_PLANTA") return "\"Que planta gira.\"";
                if (chave == "FALA_CASA") return "\"A minha casa.\"";
                if (chave == "FALA_CORREDOR") return "\"Que corredor bonito.\"";
                if (chave == "FALA_EU") return "\"Eu? Não! Ele?!\"";
                if (chave == "FALA_SIR") return "\"Sir...\"";
                if (chave == "FALA_EMPODERADO") return "\"Ele parecia bem empoderado nesta pintura.\"";
                if (chave == "FALA_AZUL") return "\"Porque é que o Sir ??? está em azul?\"";
                if (chave == "FALA_REPETIDA") return "\"Novamente a olhar para a mesma pintura.\"";
                if (chave == "FALA_CORREDOR_LOOP") return "\"Ainda há pouco estava neste corredor, o que fui lá fazer?\"";
                if (chave == "PORTA_CHAVE") return "Esta porta só pode ser aberta com a chave correta.";
                if (chave == "PRECISA_CHAVE") return "É necessário a chave correta.";
                if (chave == "PUZZLE_INCOMPLETO") return "Faltam pedaços.";
                if (chave == "FALA_ESPELHO") return "\"Não posso olhar para o espelho, por agora, dá-me dor de cabeça.\"";
                if (chave == "ARMARIO_FORCA") return "Este armário só pode ser aberto à força.";
                if (chave == "BEM_VINDO") return "Bem-vindo.";
                if (chave == "USE_SETAS") return "Use as setas para mover a sua visão.";
                if (chave == "PUZZLE_TILE_DICA") return "Clique nos azulejos para resolver o puzzle.";
                if (chave == "MENSAGEM_ERRO_DEBUG") return "Se estiveres a ler isto então encontraste um bug, reporta-o por favor.";

                //Inventário
                if (chave == "INVENTARIO_CHEIO") return "Inventário cheio!";
                if (chave == "ITEM_OBTIDO") return "Obtido:";
                if (chave == "ChaveA") return "Chave";
                if (chave == "ChaveB") return "Chave";
                if (chave == "PeDeCabra") return "Pé de Cabra";
                if (chave == "Veste") return "Veste";
                if (chave == "Coroa") return "Coroa";
                if (chave == "ChaveP") return "Chave";
                if (chave == "Quadro") return "Quadro";
                if (chave == "Quadro1") return "Quadro";
                if (chave == "Quadro2") return "Quadro";
                if (chave == "Quadro3") return "Quadro";
                if (chave == "Quadro4") return "Quadro";
                if (chave == "Quadro5") return "Quadro";
                if (chave == "Quadro6") return "Quadro";
                if (chave == "Quadro7") return "Quadro";
                if (chave == "Quadro8") return "Quadro";
                if (chave == "Quadro9") return "Quadro";
                if (chave == "Quadro10") return "Quadro";
                if (chave == "Quadro11") return "Quadro";
                if (chave == "Quadro12") return "Quadro";
                if (chave == "Papel1") return "Pedaço de Papel";
                if (chave == "Papel2") return "Pedaço de Papel";
                if (chave == "Papel3") return "Pedaço de Papel";
                if (chave == "Papel4") return "Pedaço de Papel";

                //Menu
                if (chave == "MENU_CONTINUAR") return "Continuar";
                if (chave == "MENU_RESOLUCAO") return "Resolução";
                if (chave == "MENU_SAIR_DO_JOGO") return "Sair do jogo";
                if (chave == "NOME_DO_JOGO") return "Paradoxo do Destino";
                if (chave == "MUSICA_LIGADA") return "Música Ligada";
                if (chave == "MUSICA_DESLIGADA") return "Música Desligada";
                if (chave == "MENU_RESET_SAVE") return "Reiniciar o jogo";
                break;

        }

        return chave;
    }
}
