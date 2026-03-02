using System.Collections.Generic;

public class Choice
{
	public string Label { get; set; }
	public string NextNodeId { get; set; }

	public Choice(string label, string nextNodeId)
	{
		Label = label;
		NextNodeId = nextNodeId;
	}
}

public class StoryNode
{
	public string Id { get; set; }
	public string Text { get; set; }
	public List<Choice> Choices { get; set; }
	public bool IsEnding { get; set; }
	public string EndingType { get; set; } // "bad" or "good"
	public string EndingTitle { get; set; }

	public StoryNode(string id, string text, List<Choice> choices = null,
					 bool isEnding = false, string endingType = null, string endingTitle = null)
	{
		Id = id;
		Text = text;
		Choices = choices ?? new List<Choice>();
		IsEnding = isEnding;
		EndingType = endingType;
		EndingTitle = endingTitle;
	}
}

public static class StoryData
{
	public static Dictionary<string, StoryNode> GetAllNodes()
	{
		var nodes = new Dictionary<string, StoryNode>();

		// NODE 1 — INICI (La Taverna)
		nodes["node1"] = new StoryNode(
			"node1",
			"Trobes un mapa del tresor a la tovallola de paper del teu entrepà. Què fas?",
			new List<Choice>
			{
				new Choice("Sortir corrent cap al castell sense pensar", "node2"),
				new Choice("Estudiar el mapa detingudament", "node3"),
				new Choice("Vendre el mapa al taverner per pagar l'entrepà", "final1")
			}
		);

		// NODE 2 — El Camí del Bosc
		nodes["node2"] = new StoryNode(
			"node2",
			"El GPS no funciona. Hi ha un llop enorme al mig del camí mirant-te fixament.",
			new List<Choice>
			{
				new Choice("Lluitar contra el llop amb les mans nues", "final2"),
				new Choice("Intentar esquivar-lo pels arbustos", "node4"),
				new Choice("Fer-li una foto per xarxes socials", "final3")
			}
		);

		// NODE 3 — La Biblioteca
		nodes["node3"] = new StoryNode(
			"node3",
			"Estudiant el mapa, descobreixes una ruta alternativa per les clavegueres de la ciutat.",
			new List<Choice>
			{
				new Choice("Anar per les clavegueres", "node5"),
				new Choice("Ignorar-ho i anar pel camí normal de totes formes", "node2"),
				new Choice("Quedar-te a llegir llibres d'aventures en lloc de viure-les", "final4")
			}
		);

		// NODE 4 — L'Entrada del Castell
        nodes["node4"] = new StoryNode(
            "node4",
            "El castell! Un guàrdia dorm profundament recolzat a la llança. Ronca fort.",
            new List<Choice>
            {
                new Choice("Eliminar el guàrdia silenciosament", "final5"),
                new Choice("Passar de puntetes molt lentament", "node6"),
                new Choice("Despertar el guàrdia i demanar-li permís educadament", "final6")
            }
        );

        // NODE 5 — Les Clavegueres
        nodes["node5"] = new StoryNode(
            "node5",
            "Les clavegueres estan habitades per una confraria de rates gegants amb sindicat.",
            new List<Choice>
            {
                new Choice("Lluitar contra les rates", "final7"),
                new Choice("Oferir-los el teu entrepà com a ofrena de pau", "node6"),
                new Choice("Tornar enrere", "node3")
            }
        );

        // NODE 6 — La Sala del Tresor
        nodes["node6"] = new StoryNode(
            "node6",
            "El cofre daurat és allà! Al costat, un drac enorme dorm sobre un munt de monedes. Ronca. Fins i tot adormit fa pudor.",
            new List<Choice>
            {
                new Choice("Agafar el tresor sense fer soroll", "node7"),
                new Choice("Matar el drac primer per seguretat", "final8"),
                new Choice("Despertar el drac per negociar una comissió", "final9")
            }
        );

        // NODE 7 — La Fugida
        nodes["node7"] = new StoryNode(
            "node7",
			"Tens el cofre! Pesa el que pesa un cotxe petit. L'alarma del castell sona. El drac s'ha despertat. Tens 10 segons.",
            new List<Choice>
            {
                new Choice("Córrer amb tot el que tens cap a la sortida", "final10"),
				new Choice("Tornar a buscar un carretó per no fer-te mal a l'esquena", "final10b")
            }
        );

        // FINALS
		nodes["final1"] = new StoryNode(
			"final1",
			"FINAL: \"El Millor Negoci\"\n\nVens el mapa per 3,50€. El taverner segueix el mapa, troba el tresor i es compra tres illes al Carib.\n\nTu acabes rentant plats al seu restaurant de luxe.",
			isEnding: true, endingType: "bad", endingTitle: "El Millor Negoci"
		);

		nodes["final2"] = new StoryNode(
			"final2",
			"FINAL: \"Proteïna Natural\"\n\nLluites contra el llop amb les mans nues. El llop guanya per K.O. tècnic al primer round.\n\nAl menys has servit com a esmorzar nutritiu i ecològic.",
			isEnding: true, endingType: "bad", endingTitle: "Proteïna Natural"
		);

		nodes["final3"] = new StoryNode(
			"final3",
			"FINAL: \"Viral, però Mort\"\n\nFent la foto perfecta per Instagram, caus d'un precipici que no havies vist per mirar la pantalla.\n\nLa foto tenia 3 likes. Cap d'ells era del llop.",
			isEnding: true, endingType: "bad", endingTitle: "Viral, però Mort"
		);

		nodes["final4"] = new StoryNode(
			"final4",
			"FINAL: \"Carrera Acadèmica\"\n\nEt quedes llegint i mai surts de la biblioteca. 40 anys després, et doctores en \"Tresors Hipotètics: Una Anàlisi Socioeconòmica\".\n\nNingú llegeix la teva tesi. Ni tu mateix.",
			isEnding: true, endingType: "bad", endingTitle: "Carrera Acadèmica"
		);

		nodes["final5"] = new StoryNode(
			"final5",
			"FINAL: \"Drama Familiar\"\n\nElimines el guàrdia silenciosament. Resulta que era el germà bessó del rei.\n\nAra ets l'enemic públic número 1 i la teva cara surt en totes les monedes... a la llista de busca i captura.",
			isEnding: true, endingType: "bad", endingTitle: "Drama Familiar"
		);

		nodes["final6"] = new StoryNode(
			"final6",
			"FINAL: \"Sospitós Habitual\"\n\nDemanes permís educadament al guàrdia. Et mira de dalt a baix i t'empresona per \"excés de cortesia sospitosa\".\n\nAl calabós, almenys, l'entrepà era gratis.",
			isEnding: true, endingType: "bad", endingTitle: "Sospitós Habitual"
		);

		nodes["final7"] = new StoryNode(
			"final7",
			"FINAL: \"Derrota Democràtica\"\n\nLluites contra les rates. Convoquen una assemblea extraordinària i voten democràticament expulsar-te.\n\nPerds per votació 47 a 1. L'únic vot a favor era teu, però l'han invalidat per conflicte d'interessos.",
			isEnding: true, endingType: "bad", endingTitle: "Derrota Democràtica"
		);

		nodes["final8"] = new StoryNode(
			"final8",
			"FINAL: \"Error de Diagnòstic\"\n\nMates el drac heroicament! Però... era de peluix encantat. Un souvenir del parc d'atraccions medieval.\n\nEl tresor, que era un holograma alimentat per la màgia del drac, s'evapora.",
			isEnding: true, endingType: "bad", endingTitle: "Error de Diagnòstic"
		);

		nodes["final9"] = new StoryNode(
			"final9",
			"FINAL: \"Menú Degustació\"\n\nDespertes el drac per negociar. El drac t'escolta amb atenció, assenteix i t'ofereix un lloc privilegiat al seu menú degustació.\n\nDe primer, de segon i de postres. Amb maridatge de foc.",
			isEnding: true, endingType: "bad", endingTitle: "Menú Degustació"
		);

		nodes["final10"] = new StoryNode(
			"final10",
			"FINAL: \"Contra Tot Pronòstic\" ★\n\nCorres com mai a la vida! El drac t'escup foc, els guàrdies et llancen fletxes, un gat et fa la traveta a la sortida...\n\nPerò surts! Amb el cofre! Ets ric!\n\nContra tot pronòstic, en Baldiri, aventurer de 3a categoria amb llicència caducada, ha aconseguit el tresor llegendari.\n\nAra, si poguessis trobar algú que t'obri el cofre...",
			isEnding: true, endingType: "good", endingTitle: "Contra Tot Pronòstic"
		);

		nodes["final10b"] = new StoryNode(
			"final10b",
			"FINAL: \"Ergonomia Mortal\"\n\nTornes a buscar un carretó perquè no vols fer-te mal a l'esquena. El drac t'agafa.\n\nLa seva quiropraxista, almenys, t'agraeix la feina. \"Mai havia vist una columna vertebral tan ben alineada\", diu, observant les teves restes.",
			isEnding: true, endingType: "bad", endingTitle: "Ergonomia Mortal"
		);

		return nodes;
	}
}
