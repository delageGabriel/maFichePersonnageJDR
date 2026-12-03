using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Windows.Forms;
using maFichePersonnageJDR.Classe;
using maFichePersonnageJDR.View.Formulaires;
using System.Linq;
using System.Text;

namespace maFichePersonnageJDR.Formulaires
{
    public partial class FormulaireInfosGenerales : Form
    {
        /**************************************************
         * 
         * ATTRIBUTS
         * 
         *************************************************/
        private int[] pointsPvEnergie =
        {
            22,
            27,
            33,
            40,
            48,
            57,
            67,
            78,
            90,
            103,
            117,
            131,
            145,
            158,
            170,
            181,
            191,
            200,
            208,
            215
        };

        private int[] pointsCaracteristiques =
        {
            115,
            115,
            115,
            120,
            120,
            120,
            128,
            128,
            128,
            138,
            138,
            138,
            150,
            150,
            150,
            165,
            165,
            165,
            178,
            190
        };

        private int[] pointsCompetencesCombats =
        {
            4,
            4,
            4,
            5,
            5,
            5,
            7,
            7,
            7,
            10,
            10,
            10,
            10,
            12,
            12,
            12,
            13,
            13,
            13,
            16
        };

        private int[] pointsCompetencesCorps =
        {
            20,
            27,
            34,
            42,
            49,
            56,
            64,
            71,
            78,
            86,
            93,
            100,
            108,
            115,
            122,
            130,
            137,
            145,
            152,
            160
        };

        private int[] pointsCompetencesEsprit =
        {
            20,
            24,
            28,
            32,
            37,
            41,
            45,
            49,
            53,
            58,
            62,
            66,
            70,
            74,
            79,
            83,
            87,
            91,
            95,
            100
        };

        private int[] pointsCompetencesRelationnel =
        {
            20,
            25,
            30,
            36,
            41,
            46,
            51,
            57,
            62,
            67,
            72,
            78,
            83,
            88,
            93,
            99,
            104,
            109,
            114,
            120
        };

        private int pointsSpecialites = 400;

        private int[] pointsRepartitionsSortsAptitudes =
        {
            25,
            33,
            41,
            49,
            57,
            65,
            73,
            81,
            89,
            97,
            105,
            113,
            121,
            129,
            137,
            145,
            153,
            160,
            168,
            175
        };

        /// <summary>
        /// Accesseurs et Mutateurs
        /// </summary>
        public string PrenomPersonnage { get => txtBoxPrenom.Text; set => txtBoxPrenom.Text = value; }
        public string NomPersonnage { get => txtBoxNom.Text; set => txtBoxNom.Text = value; }
        public string RacePersonnage { get => TxtBoxRace.Text; set => TxtBoxRace.Text = value; }
        public int NiveauPersonnage { get => Convert.ToInt32(nudNiveau.Value); set => nudNiveau.Value = value; }
        //public int ExperiencePersonnage { get => Convert.ToInt32(nudExpériencePersonnage.Value); set => nudExpériencePersonnage.Value = value; }
        public string HistoirePersonnage { get => rtbHistoire.Text; set => rtbHistoire.Text = value; }

        //private Dictionary<Control, Rectangle> dictionaryControlOriginalSize = new Dictionary<Control, Rectangle>();
        //private Dictionary<Label, Tuple<Rectangle, float>> dictionaryLabelOriginalSize = new Dictionary<Label, Tuple<Rectangle, float>>();

        public FormulaireInfosGenerales()
        {
            InitializeComponent();
        }

        #region EVENEMENTS
        /***********************************************
         * 
         * EVENEMENTS
         * 
         **********************************************/
        private void FormulaireInfosGenerales_Load(object sender, EventArgs e)
        {
            /// Par défaut le personnage est niveau 1, donc on peut déjà faire le calcul.
            CalculRepartitionCaracteristiques();
            CalculRepartitionCompetencesCorps();
            CalculRepartitionCompetencesEsprit();
            CalculRepartitionCompetencesRelationnelles();
            CalculRepartitionCompetencesCombats();
            GetAllSpecialites();
            GetClassesSortsAptitudes();
            DisplayArmesName();
            DisplayArmuresName();
            DisplayObjetsName();
            DisplayAttributesName();

            // Cas où l'on edit un personnage existant
            if (GlobaleVariables.IsEdit)
            {
                EditPersonnage();
            }
        }

        /// <summary>
        /// Méthode pour sauvegarder les informations de l'utilisateur
        /// en cliquant sur le bouton sauvegarder
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnSaveInfos_Click(object sender, EventArgs e)
        {
            // CreatePersonnageFichePDF();
            ExportHtmlToFile(BuildHtml());
            //Console.WriteLine("########### Classe : FormulaireInfosGenerales; Méthode : btnSaveInfos_Click; ###########");
            //#region Initialisation des variables
            //FormEditMenu formEditMenu = new FormEditMenu();
            //FormulaireAttributs formulaireAttributs = new FormulaireAttributs();
            //#endregion

            //try
            //{
            //    if (GlobaleVariables.IsEdit)
            //    {
            //        //string niveauSuivant = Utils.DeleteCharacterFromString(lblPointsRestants.Text, "/");

            //        // Mise à jour du niveau du personnage
            //        if (nudNiveau.Value != Controller.PersonnageController.GetNiveauPersonnage(GlobaleVariables.IdPersonnage))
            //        {
            //            Controller.PersonnageController.SetValueField("niveau_personnage", GlobaleVariables.IdPersonnage, nudNiveau.Value);
            //        }

            //        // Mise à jour du nombre de points à atteindre pour le niveau suivant du personnage
            //        //if (int.Parse(niveauSuivant) != Controller.PersonnageController.GetNiveauSuivantPersonnage(GlobaleVariables.IdPersonnage))
            //        //{
            //        //    Controller.PersonnageController.SetValueField("niveau_suivant_personnage", GlobaleVariables.IdPersonnage, niveauSuivant);
            //        //}

            //        // Mise à jour du nombre de points d'expérience acquis par le personnage
            //        //if (nudExpériencePersonnage.Value != Controller.PersonnageController.GetExperiencePersonnage(GlobaleVariables.IdPersonnage))
            //        //{
            //        //    Controller.PersonnageController.SetValueField("experience_personnage", GlobaleVariables.IdPersonnage, nudExpériencePersonnage.Value);
            //        //}

            //        // Mise à jour l'histoire du personnage
            //        if (rtbHistoire.Text != Controller.PersonnageController.GetHistoirePersonnage(GlobaleVariables.IdPersonnage))
            //        {
            //            Controller.PersonnageController.SetValueField("histoire_personnage", GlobaleVariables.IdPersonnage, rtbHistoire.Text);
            //        }

            //        // Mise à jour des langues parlées par le personnage
            //        //if (rtbLangues.Text != Controller.PersonnageController.GetLanguesPersonnage(GlobaleVariables.IdPersonnage))
            //        //{
            //        //    Controller.PersonnageController.SetValueField("langues_personnage", GlobaleVariables.IdPersonnage, rtbLangues.Text);
            //        //}

            //        formEditMenu.Show();
            //    }
            //    else
            //    {
            //        string sexe = "";

            //        /**
            //         * Test du PRENOM
            //         */
            //        if (String.IsNullOrEmpty(txtBoxPrenom.Text))
            //        {
            //            MessageBox.Show("Le champ « Prénom » doit être rempli !");
            //            return;
            //        }

            //        /**
            //         * Test du NOM
            //         */
            //        if (String.IsNullOrEmpty(txtBoxNom.Text))
            //        {
            //            MessageBox.Show("Le champ « Nom » doit être rempli !");
            //            return;
            //        }

            //        /**
            //         * Test RACE
            //         */
            //        if (String.IsNullOrEmpty(TxtBoxRace.Text))
            //        {
            //            MessageBox.Show("Le champ « Race » doit être rempli !");
            //            return;
            //        }

            //        /**
            //         * Test PERSONNAGE EXISTE DEJA
            //         */
            //        if (!Controller.PersonnageController.CheckPersonnageExist(NomPersonnage, PrenomPersonnage))
            //        {
            //            MessageBox.Show("Le personnage existe déjà en base !");
            //            return;
            //        }

            //        // Si tout est bon, on sauvegarde les informations et on créait le personnage
            //        //Controller.PersonnageController.SaveInformationsPersonnage(PrenomPersonnage, NomPersonnage, RacePersonnage, NiveauPersonnage,
            //        //    sexe, HistoirePersonnage);

            //        GlobaleVariables.IdPersonnage = Controller.PersonnageController.GetIdPersonnageByNameAndSurname(NomPersonnage,
            //            PrenomPersonnage);

            //        formulaireAttributs.Show();
            //    }

            //    MessageBox.Show("Formulaire sauvegardé !");
            //    GlobaleVariables.IsClosedProgrammatically = true;
            //    this.Close();
            //}
            //catch (Exception exception)
            //{
            //    throw exception;
            //}

            //Console.WriteLine("########### FIN Méthode btnSaveInfos_Click ###########");
        }
        /// <summary>
        /// Vide la RichTextBoxHistoire
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnViderHistoire_Click(object sender, EventArgs e)
        {
            rtbHistoire.Text = rtbHistoire.Text.Remove(0, rtbHistoire.TextLength);
        }

        private void nudNiveau_ValueChanged(object sender, EventArgs e)
        {
            /// Simple sécurité pour éviter d'avoir un surplus de points de vie
            /// ou énergie.
            numUpDwnPtsVie.Value = 0;
            numUpDwnPtsEnergie.Value = 0;

            /// Même logique avec les caractéristiques.
            numUpDwnPtsCorps.Value = 25;
            numUpDwnPtsEsprit.Value = 25;
            numUpDwnPtsRelationnel.Value = 25;

            /// Même logique...
            foreach (Control ctrl in pnlCompetencesSpeciales.Controls)
            {
                if (ctrl is NumericUpDown nud)
                {
                    if (nud.Maximum < 0)
                        nud.Maximum = 25;
                    nud.Value = 0;
                }
            }

            /// Même logique...
            foreach (Control ctrl in pnlCompetencesCorps.Controls)
            {
                if (ctrl is NumericUpDown nud)
                {
                    if (nud.Maximum < 0)
                        nud.Maximum = 20;
                    nud.Value = 0;
                }
            }

            /// ...
            foreach (Control ctrl in pnlCompetencesEsprits.Controls)
            {
                if (ctrl is NumericUpDown nud)
                {
                    if (nud.Maximum < 0)
                        nud.Maximum = 20;
                    nud.Value = 0;
                }
            }

            /// ...
            foreach (Control ctrl in pnlCompetencesRelationnelles.Controls)
            {
                if (ctrl is NumericUpDown nud)
                {
                    if (nud.Maximum < 0)
                        nud.Maximum = 20;
                    nud.Value = 0;
                }
            }

            GetPointsVieEnergieByLevelAndSize();
            CalculRepartitionCaracteristiques();
            CalculRepartitionCompetencesCorps();
            CalculRepartitionCompetencesEsprit();
            CalculRepartitionCompetencesRelationnelles();
            CalculRepartitionCompetencesCombats();
        }

        private void FormulaireInfosGenerales_Resize(object sender, EventArgs e)
        {
        }
        private void cbBxTaille_SelectedIndexChanged(object sender, EventArgs e)
        {
            /***
             * PAGE CARACTERISTIQUES COMPETENCES
             */
            /// Simple sécurité pour éviter d'avoir un surplus de points de vie
            /// ou énergie.
            if (numUpDwnPtsVie.Value > 0 || numUpDwnPtsEnergie.Value > 0)
            {
                numUpDwnPtsVie.Value = 0;
                numUpDwnPtsEnergie.Value = 0;
            }
            /// Simple sécurité pour éviter d'avoir un surplus de points de vie
            /// ou énergie.
            numUpDwnPtsVie.Value = 0;
            numUpDwnPtsEnergie.Value = 0;

            /// Même logique avec les caractéristiques.
            numUpDwnPtsCorps.Value = 25;
            numUpDwnPtsEsprit.Value = 25;
            numUpDwnPtsRelationnel.Value = 25;

            /// Même logique...
            foreach (Control ctrl in pnlCompetencesSpeciales.Controls)
            {
                if (ctrl is NumericUpDown nud)
                {
                    if (nud.Maximum < 0)
                        nud.Maximum = 25;
                    nud.Value = 0;
                }
            }

            /// Même logique...
            foreach (Control ctrl in pnlCompetencesCorps.Controls)
            {
                if (ctrl is NumericUpDown nud)
                {
                    if (nud.Maximum < 0)
                        nud.Maximum = 20;
                    nud.Value = 0;
                }
            }

            /// ...
            foreach (Control ctrl in pnlCompetencesEsprits.Controls)
            {
                if (ctrl is NumericUpDown nud)
                {
                    if (nud.Maximum < 0)
                        nud.Maximum = 20;
                    nud.Value = 0;
                }
            }

            /// ...
            foreach (Control ctrl in pnlCompetencesRelationnelles.Controls)
            {
                if (ctrl is NumericUpDown nud)
                {
                    if (nud.Maximum < 0)
                        nud.Maximum = 20;
                    nud.Value = 0;
                }
            }

            GetPointsVieEnergieByLevelAndSize();
            CalculRepartitionCaracteristiques();
            CalculRepartitionCompetencesCorps();
            CalculRepartitionCompetencesEsprit();
            CalculRepartitionCompetencesRelationnelles();
            CalculRepartitionCompetencesCombats();

            /***
             * PAGE SORTS ET APTITUDES
             */
            for (int i = 0; i < chkdLstBxJeuxSortsAptitudes.Items.Count; i++)
            {
                chkdLstBxJeuxSortsAptitudes.SetItemChecked(i, false);
            }
        }

        private void numUpDwnPtsVie_ValueChanged(object sender, EventArgs e)
        {
            CalculRepartitionPVEnergie();
        }

        private void numUpDwnPtsEnergie_ValueChanged(object sender, EventArgs e)
        {
            CalculRepartitionPVEnergie();
        }

        private void numUpDwnPtsCorps_ValueChanged(object sender, EventArgs e)
        {
            CalculRepartitionCaracteristiques();
        }

        private void numUpDwnPtsEsprit_ValueChanged(object sender, EventArgs e)
        {
            CalculRepartitionCaracteristiques();
        }

        private void numUpDwnPtsRelationnel_ValueChanged(object sender, EventArgs e)
        {
            CalculRepartitionCaracteristiques();
        }
        private void numUpDwnCompetencesCombat_ValueChanged(object sender, EventArgs e)
        {
            CalculRepartitionCompetencesCombats();
        }
        private void numUpDwnCompetencesCorps_ValueChanged(object sender, EventArgs e)
        {
            CalculRepartitionCompetencesCorps();
        }
        private void numUpDwnCompetencesEsprit_ValueChanged(object sender, EventArgs e)
        {
            CalculRepartitionCompetencesEsprit();
        }
        private void numUpDwnCompetencesRelationnelles_ValueChanged(object sender, EventArgs e)
        {
            CalculRepartitionCompetencesRelationnelles();
        }

        private void numUpDwnSpecialites_ValueChanged(object sender, EventArgs e)
        {
            CalculRepartitionSpecialites();
        }

        private void checkBoxJeuxSortsAptitude_ItemChecked(object sender, ItemCheckEventArgs e)
        {
            int limite = 0;

            /// Si aucune taille n'est sélectionnée on quitte la méthode
            /// avec un message d'alerte pour éviter un bug.
            if (cbBxTaille.SelectedItem == null)
            {
                MessageBox.Show("Veuillez choisir une taille");
                e.NewValue = CheckState.Unchecked;

                return;
            }

            /// Changer la limite en fonction de la taille choisie
            /// pour la créature.
            switch (cbBxTaille.SelectedItem.ToString())
            {
                case "Minuscule":
                    limite = 1;
                    break;
                case "Petit":
                    limite = 2;
                    break;
                case "Moyen":
                    limite = 2;
                    break;
                case "Grand":
                    limite = 3;
                    break;
                case "Très grand":
                    limite = 4;
                    break;
                case "Gigantesque":
                    limite = 5;
                    break;
                default:
                    limite = 0;
                    Console.WriteLine("Pas de bonne taille !");
                    break;
            }

            var checkedListBox = (CheckedListBox)sender;

            // l’item concerné
            string valeur = checkedListBox.Items[e.Index].ToString();

            if (e.NewValue == CheckState.Checked)
            {
                /// On gère ici les limitations dû à la taille.
                if (lstBxChoixSortsAptitudes.Items.Count == limite)
                {
                    MessageBox.Show("Vous ne pouvez choisir que " + limite.ToString() + " jeux de sorts et aptitudes !");
                    e.NewValue = CheckState.Unchecked;

                    return;
                }
                lstBxChoixSortsAptitudes.Items.Add(valeur);
            }
            else
            {
                lstBxChoixSortsAptitudes.Items.Remove(valeur);
            }
        }
        private void lstBxChoixSortsAptitudes_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstBxChoixSortsAptitudes.SelectedItem is null)
            {
                Console.WriteLine("Liste des choix vide !");
                return;
            }
            else
            {
                string classeChoice = lstBxChoixSortsAptitudes.SelectedItem.ToString();

                GetTreeSortsAptitudes(classeChoice);
            }
        }
        private void linkLabelAptitudeSort_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            LinkLabel link = sender as LinkLabel;

            FormAptitude formAptitude = new FormAptitude();
            formAptitude.AptitudeValues = GetAptitude(link.Text);

            /// Si Domaine est vide, le reste doit forcément l'être aussi
            if (formAptitude.AptitudeValues["Domaine"] == string.Empty)
            {
                FormSorts formSorts = new FormSorts();
                formSorts.SortValues = GetSort(link.Text);

                formSorts.Show();
            }
            else
                formAptitude.Show();
        }
        private void btnValiderSortsAptitudesPersonnage_Click(object sender, EventArgs e)
        {
            int niveau = (int)nudNiveau.Value;

            DialogResult result = MessageBox.Show(
                "Êtes-vous sûr de vouloir ces classes ? Une fois validé, aucun retour en arrière n'est possible.",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
                );

            if (result == DialogResult.Yes)
            {
                nudRepartitionPointSortsAptitudes.Enabled = true;
                btnValiderRepartitionPointsSortAptitude.Enabled = true;

                double multiplicateur = 0.0;

                /// Changer le multiplicateur en fonction de la taille choisie
                /// pour la créature.
                switch (cbBxTaille.SelectedItem.ToString())
                {
                    case "Minuscule":
                        multiplicateur = 0.6;
                        break;
                    case "Petit":
                        multiplicateur = 1;
                        break;
                    case "Moyen":
                        multiplicateur = 1;
                        break;
                    case "Grand":
                        multiplicateur = 1.5;
                        break;
                    case "Très grand":
                        multiplicateur = 2;
                        break;
                    case "Gigantesque":
                        multiplicateur = 3;
                        break;
                    default:
                        multiplicateur = 2;
                        Console.WriteLine("Pas de bonne taille !");
                        break;
                }

                int ptsRepartitionSortsAptitudes = (int)(pointsRepartitionsSortsAptitudes[niveau - 1] * multiplicateur);

                lblPointsRepartitionSortAptitude.Text = "Points restants : " + ptsRepartitionSortsAptitudes.ToString();
                chkdLstBxJeuxSortsAptitudes.Enabled = false;
            }
        }

        private void nudRepartitionPointSortsAptitudes_ValueChanged(object sender, EventArgs e)
        {
            CalculRepartitionPointsClasse();

            int valeurPointsRepartis = (int)nudRepartitionPointSortsAptitudes.Value;
            int seuilUn = int.Parse(lblPtsCmptUn.Text);
            int seuilDeux = int.Parse(lblPtsCmptDeux.Text);
            int seuilTrois = int.Parse(lblPtsCmptTrois.Text);
            int seuilQuatre = int.Parse(lblPtsCmptQuatre.Text);
            int seuilCinq = int.Parse(lblPtsCmptCinq.Text);
            int seuilSix = int.Parse(lblPtsCmptSix.Text);
            int seuilSept = int.Parse(lblPtsCmptSept.Text);
            int seuilHuit = int.Parse(lblPtsCmptHuit.Text);
            int seuilNeuf = int.Parse(lblPtsCmpNeuf.Text);
            int seuilDix = int.Parse(lblPtsCmptDix.Text);

            if (valeurPointsRepartis >= seuilUn)
                lblPtsCmptUn.ForeColor = Color.Green;
            if (valeurPointsRepartis >= seuilDeux)
                lblPtsCmptDeux.ForeColor = Color.Green;
            if (valeurPointsRepartis >= seuilTrois)
                lblPtsCmptTrois.ForeColor = Color.Green;
            if (valeurPointsRepartis >= seuilQuatre)
                lblPtsCmptQuatre.ForeColor = Color.Green;
            if (valeurPointsRepartis >= seuilCinq)
                lblPtsCmptCinq.ForeColor = Color.Green;
            if (valeurPointsRepartis >= seuilSix)
                lblPtsCmptSix.ForeColor = Color.Green;
            if (valeurPointsRepartis >= seuilSept)
                lblPtsCmptSept.ForeColor = Color.Green;
            if (valeurPointsRepartis >= seuilHuit)
                lblPtsCmptHuit.ForeColor = Color.Green;
            if (valeurPointsRepartis >= seuilNeuf)
                lblPtsCmpNeuf.ForeColor = Color.Green;
            if (valeurPointsRepartis >= seuilDix)
                lblPtsCmptDix.ForeColor = Color.Green;
        }

        private void btnValiderRepartitionPointsSortAptitude_Click(object sender, EventArgs e)
        {
            if (lblPtsCmptUn.ForeColor == Color.Green)
            {
                Label labelCompetence = new Label();
                labelCompetence.Text = lnkLblCmptUne.Text;
                flpSortsAptitudesPersonnages.Controls.Add(labelCompetence);

                lblPtsCmptUn.ForeColor = Color.Black;
            }
            if (lblPtsCmptDeux.ForeColor == Color.Green)
            {
                Label labelCompetence = new Label();
                labelCompetence.Text = lnkLblCmptDeux.Text;
                flpSortsAptitudesPersonnages.Controls.Add(labelCompetence);

                lblPtsCmptDeux.ForeColor = Color.Black;
            }
            if (lblPtsCmptTrois.ForeColor == Color.Green)
            {
                Label labelCompetence = new Label();
                labelCompetence.Text = lnkLblCmptTrois.Text;
                flpSortsAptitudesPersonnages.Controls.Add(labelCompetence);

                lblPtsCmptTrois.ForeColor = Color.Black;
            }
            if (lblPtsCmptQuatre.ForeColor == Color.Green)
            {
                Label labelCompetence = new Label();
                labelCompetence.Text = lnkLblCmptQuatre.Text;
                flpSortsAptitudesPersonnages.Controls.Add(labelCompetence);

                lblPtsCmptQuatre.ForeColor = Color.Black;
            }
            if (lblPtsCmptCinq.ForeColor == Color.Green)
            {
                Label labelCompetence = new Label();
                labelCompetence.Text = lnkLblCmptCinq.Text;
                flpSortsAptitudesPersonnages.Controls.Add(labelCompetence);

                lblPtsCmptCinq.ForeColor = Color.Black;
            }
            if (lblPtsCmptSix.ForeColor == Color.Green)
            {
                Label labelCompetence = new Label();
                labelCompetence.Text = lnkLblCmptSix.Text;
                flpSortsAptitudesPersonnages.Controls.Add(labelCompetence);

                lblPtsCmptSix.ForeColor = Color.Black;
            }
            if (lblPtsCmptSept.ForeColor == Color.Green)
            {
                Label labelCompetence = new Label();
                labelCompetence.Text = lnkLblCmptSept.Text;
                flpSortsAptitudesPersonnages.Controls.Add(labelCompetence);

                lblPtsCmptSept.ForeColor = Color.Black;
            }
            if (lblPtsCmptHuit.ForeColor == Color.Green)
            {
                Label labelCompetence = new Label();
                labelCompetence.Text = lnkLblCmptHuit.Text;
                flpSortsAptitudesPersonnages.Controls.Add(labelCompetence);

                lblPtsCmptHuit.ForeColor = Color.Black;
            }
            if (lblPtsCmpNeuf.ForeColor == Color.Green)
            {
                Label labelCompetence = new Label();
                labelCompetence.Text = lnkLblCmptNeuf.Text;
                flpSortsAptitudesPersonnages.Controls.Add(labelCompetence);

                lblPtsCmpNeuf.ForeColor = Color.Black;
            }
            if (lblPtsCmptDix.ForeColor == Color.Green)
            {
                Label labelCompetence = new Label();
                labelCompetence.Text = lnkLblCmptDix.Text;
                flpSortsAptitudesPersonnages.Controls.Add(labelCompetence);

                lblPtsCmptDix.ForeColor = Color.Black;
            }

            /// Mise à jour de l'item sélectionné dans la listBox pour garder le décompte des points
            int index = lstBxChoixSortsAptitudes.SelectedIndex;

            if (index != -1)
            {
                string nom = lstBxChoixSortsAptitudes.SelectedItem.ToString();
                lstBxChoixSortsAptitudes.Items[index] = $"{nom};{nudRepartitionPointSortsAptitudes.Value}";
            }

            nudRepartitionPointSortsAptitudes.Value = 0;
        }
        private void FormulaireInfosGenerales_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!GlobaleVariables.IsClosedProgrammatically)
            {
                string msg = GlobaleVariables.IsEdit ? "Voulez-vous annuler l'édition du personnage ?" : "Voulez-vous annuler la création du personnage ?";
                DialogResult result = MessageBox.Show(msg, "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                // Vérifier la réponse de l'utilisateur
                if (result == DialogResult.No)
                {
                    e.Cancel = true;
                }
                else
                {
                    if (GlobaleVariables.IsEdit)
                    {
                        FormEditMenu formEditMenu = new FormEditMenu();
                        formEditMenu.Show();
                    }
                    else
                    {
                        FrmPrincipal frmPrincipal = new FrmPrincipal();
                        frmPrincipal.Show();
                    }
                }
            }
            else
            {
                GlobaleVariables.IsClosedProgrammatically = false;
            }
        }
        #endregion

        #region METHODES
        /********************************************
         * 
         * METHODES
         * 
         *******************************************/
        /// <summary>
        /// Méthode qui assigne les valeurs pour un personnage déjà existant
        /// </summary>
        private void EditPersonnage()
        {
            string sexe = Controller.PersonnageController.GetSexePersonnage(GlobaleVariables.IdPersonnage);

            // On bloque les controls qui changerait des informations trop importante
            txtBoxPrenom.Enabled = false;
            txtBoxNom.Enabled = false;
            TxtBoxRace.Enabled = false;

            // On remet les valeurs à jour dans les controls du formulaire
            txtBoxPrenom.Text = Controller.PersonnageController.GetPrenomPersonnage(GlobaleVariables.IdPersonnage);
            txtBoxNom.Text = Controller.PersonnageController.GetNomPersonnage(GlobaleVariables.IdPersonnage);
            TxtBoxRace.Text = Controller.PersonnageController.GetRacePersonnage(GlobaleVariables.IdPersonnage);
            nudNiveau.Value = Controller.PersonnageController.GetNiveauPersonnage(GlobaleVariables.IdPersonnage);
            rtbHistoire.Text = Controller.PersonnageController.GetHistoirePersonnage(GlobaleVariables.IdPersonnage);
        }
        /* PV ET ENERGIE
         */
        /// <summary>
        /// Gère le nombre de points total à répartir, entre les points de vie et énergie
        /// en fonction du niveau et de la taille de la créature.
        /// </summary>
        private int GetPointsVieEnergieByLevelAndSize()
        {
            int niveau = (int)nudNiveau.Value;
            double multiplicateur = 0.0;

            /// Si aucune taille n'est sélectionnée on quitte la méthode
            /// avec un message d'alerte pour éviter un bug.
            if (cbBxTaille.SelectedItem == null)
            {
                MessageBox.Show("Veuillez choisir une taille");
                return 0;
            }

            /// Changer le multiplicateur en fonction de la taille choisie
            /// pour la créature.
            switch (cbBxTaille.SelectedItem.ToString())
            {
                case "Minuscule":
                    multiplicateur = 0.6;
                    break;
                case "Petit":
                    multiplicateur = 1;
                    break;
                case "Moyen":
                    multiplicateur = 1;
                    break;
                case "Grand":
                    multiplicateur = 1.5;
                    break;
                case "Très grand":
                    multiplicateur = 2;
                    break;
                case "Gigantesque":
                    multiplicateur = 3;
                    break;
                default:
                    multiplicateur = 1;
                    break;
            }

            int resultat = (int)(pointsPvEnergie[niveau - 1] * multiplicateur);

            lblRepartitionPvEnergie.Text = resultat.ToString();

            return resultat;
        }
        /* CARACTERISTIQUES
         */
        /// <summary>
        /// Retourne le nombre de points de caractéristiques à répartir en fonction
        /// du niveau du personnage.
        /// </summary>
        /// <returns>
        /// Nombre de points de caractéristiques à répartir.
        /// </returns>
        private int GetPointsCaracteristiquesByLevel()
        {
            int pointsRepartir = pointsCaracteristiques[(int)nudNiveau.Value - 1]; // -1 pour avoir le bon index du tableau.

            return pointsRepartir;
        }
        /* COMPETENCES COMBATS
         */
        /// <summary>
        /// Retourne le nombre de points de compétences de relationnelles à répartir en fonction
        /// du niveau du personnage.
        /// </summary>
        /// <returns>
        /// Nombre de points de compétences de relationnelles à répartir.
        /// </returns>
        private int GetPointsCompetencesCombatByLevel()
        {
            return pointsCompetencesCombats[(int)nudNiveau.Value - 1];
        }
        /* COMPETENCES CORPS
         */
        /// <summary>
        /// Retourne le nombre de points de compétences de corps à répartir en fonction
        /// du niveau du personnage.
        /// </summary>
        /// <returns>
        /// Nombre de points de compétences de corps à répartir.
        /// </returns>
        private int GetPointsCompetencesCorpsByLevel()
        {
            return pointsCompetencesCorps[(int)nudNiveau.Value - 1];
        }
        /* COMPETENCES ESPRITS
         */
        /// <summary>
        /// Retourne le nombre de points de compétences d'esprit à répartir en fonction
        /// du niveau du personnage.
        /// </summary>
        /// <returns>
        /// Nombre de points de compétences d'esprit à répartir.
        /// </returns>
        private int GetPointsCompetencesEspritByLevel()
        {
            return pointsCompetencesEsprit[(int)nudNiveau.Value - 1];
        }
        /* COMPETENCES RELATIONNELLES
         */
        /// <summary>
        /// Retourne le nombre de points de compétences de relationnel à répartir en fonction
        /// du niveau du personnage.
        /// </summary>
        /// <returns>
        /// Nombre de points de compétences de relationnel à répartir.
        /// </returns>
        private int GetPointsCompetencesRelationnelByLevel()
        {
            return pointsCompetencesRelationnel[(int)nudNiveau.Value - 1];
        }
        /* SPECIALITES
         */
        /// <summary>
        /// Retourne toutes les spécialités disponibles à apprendre dans le jeu.
        /// </summary>
        private void GetAllSpecialites()
        {
            string oldName = string.Empty;

            /// On remplit chaque page du controleur
            foreach (TabPage pages in tbCtrlSpecialites.TabPages)
            {
                FlowLayoutPanel flp = pages.Controls.OfType<FlowLayoutPanel>().FirstOrDefault();

                if (flp == null) return;

                // Je veux réinitialiser si on change de page.
                if (oldName != pages.Text)
                {
                    oldName = pages.Text;
                    // x = 10;
                }

                string nomPage = pages.Text;

                Dictionary<int, string> kVPSpecialites = Controller.SpecialitesController.GetSpecialitesByType(nomPage);

                if (kVPSpecialites != null)
                {
                    /// Parcours des valeurs du dictionnaire
                    foreach (string value in kVPSpecialites.Values)
                    {
                        /// Obligé de créer un container pour que ça s'imbrique parfaitement dans le flowlayoutpanel

                        /// PANEL
                        /// 
                        TableLayoutPanel container = new TableLayoutPanel
                        {
                            AutoSize = true,
                            ColumnCount = 2,
                            Tag = value,
                            Name = "pnl" + value
                        };

                        /// LABEL
                        Label labelSpecialite = new Label
                        {
                            Text = value,
                            Tag = value,
                            Name = "lbl" + value,
                            AutoSize = true
                        };

                        container.Controls.Add(labelSpecialite);

                        NumericUpDown numUpDownSpecialite = new NumericUpDown
                        {
                            Minimum = 0,
                            Maximum = 100,
                            Value = 0,
                            Tag = value,
                            Name = "nud" + value,
                            Size = new Size(43, 20)
                        };

                        numUpDownSpecialite.ValueChanged += numUpDwnSpecialites_ValueChanged;

                        container.Controls.Add(numUpDownSpecialite);

                        /// Ajout du panel avec le label et le numericupdown
                        flp.Controls.Add(container);

                        // Incrémentation des coordonnées X et Y
                        // x = numUpDownSpecialite.Right + 20;
                    }
                }
            }
        }
        /// <summary>
        /// Met la liste complète des sorts et aptitudes dans la checkedlistbox des jeux
        /// de sorts et aptitudes
        /// </summary>
        private void GetClassesSortsAptitudes()
        {
            List<string> classes = Controller.ClassesJeuxController.GetClassesNames();

            foreach (string classe in classes)
            {
                chkdLstBxJeuxSortsAptitudes.Items.Add(classe);
            }
        }
        /// <summary>
        /// Permets d'obtenir toutes les aptitudes et/ou sorts d'une classe
        /// ainsi que leur seuil de point à chaque niveau.
        /// </summary>
        /// <param name="name">
        /// Le nom de la classe dont il faut récupérer l'arbre.
        /// </param>
        private void GetTreeSortsAptitudes(string name)
        {
            string[] parts = name.Split(';');

            Dictionary<int, Controller.ClassesJeux> dictionaryClassesJeu = Controller.ClassesJeuxController.GetAptitudeOrSortSkillTree(parts[0]);

            var indexZero = dictionaryClassesJeu[0];
            var indexUn = dictionaryClassesJeu[1];
            var indexDeux = dictionaryClassesJeu[2];
            var indexTrois = dictionaryClassesJeu[3];
            var indexQuatre = dictionaryClassesJeu[4];
            var indexCinq = dictionaryClassesJeu[5];
            var indexSix = dictionaryClassesJeu[6];
            var indexSept = dictionaryClassesJeu[7];
            var indexHuit = dictionaryClassesJeu[8];
            var indexNeuf = dictionaryClassesJeu[9];

            lnkLblCmptUne.Text = indexZero.Nom;
            lblPtsCmptUn.Text = indexZero.Seuil.ToString();

            lnkLblCmptDeux.Text = indexUn.Nom;
            lblPtsCmptDeux.Text = indexUn.Seuil.ToString();

            lnkLblCmptTrois.Text = indexDeux.Nom;
            lblPtsCmptTrois.Text = indexDeux.Seuil.ToString();

            lnkLblCmptQuatre.Text = indexTrois.Nom;
            lblPtsCmptQuatre.Text = indexTrois.Seuil.ToString();

            lnkLblCmptCinq.Text = indexQuatre.Nom;
            lblPtsCmptCinq.Text = indexQuatre.Seuil.ToString();

            lnkLblCmptSix.Text = indexCinq.Nom;
            lblPtsCmptSix.Text = indexCinq.Seuil.ToString();

            lnkLblCmptSept.Text = indexSix.Nom;
            lblPtsCmptSept.Text = indexSix.Seuil.ToString();

            lnkLblCmptHuit.Text = indexSept.Nom;
            lblPtsCmptHuit.Text = indexSept.Seuil.ToString();

            lnkLblCmptNeuf.Text = indexHuit.Nom;
            lblPtsCmpNeuf.Text = indexHuit.Seuil.ToString();

            lnkLblCmptDix.Text = indexNeuf.Nom;
            lblPtsCmptDix.Text = indexNeuf.Seuil.ToString();
        }
        private Dictionary<string, string> GetAptitude(string name)
        {
            return Controller.NewAptitudesController.GetAptitudeInformationsByName(name);
        }
        private Dictionary<string, string> GetSort(string name)
        {
            return Controller.SortsController.GetSortInformationsByName(name);
        }
        /* PV ET ENERGIE
         */
        /// <summary>
        /// Fais le calcul de la répartition des points de vie et énergie et fixe
        /// un maximum aux PV et énergie, une fois les points de répartition à 0,
        /// et mets à jour le nombre de points restants.
        /// </summary>
        private void CalculRepartitionPVEnergie()
        {
            /// Récupération du nombre de points à répartir en fonction du niveau et de la taille,
            /// puis le nombre de points restants à répartir
            int valeurPointsPvEnergie = GetPointsVieEnergieByLevelAndSize();
            valeurPointsPvEnergie = valeurPointsPvEnergie - ((int)numUpDwnPtsVie.Value + (int)numUpDwnPtsEnergie.Value);

            /// On fixe le maximum ici en fonction du nombre de points restants
            if (valeurPointsPvEnergie == 0)
            {
                numUpDwnPtsVie.Maximum = numUpDwnPtsVie.Value;
                numUpDwnPtsEnergie.Maximum = numUpDwnPtsEnergie.Value;
            }
            else
            {
                numUpDwnPtsVie.Maximum = 999;
                numUpDwnPtsEnergie.Maximum = 999;
            }

            lblRepartitionPvEnergie.Text = valeurPointsPvEnergie.ToString(); // On ré-affiche les points restants à répartir.
        }
        /* CARACTERISTIQUES
         */
        /// <summary>
        /// Fais le calcul de la répartition des points de caractéristiques
        /// un maximum aux caractéristiques, une fois les points de répartition à 0,
        /// et mets à jour le nombre de points restants.
        /// </summary>
        private void CalculRepartitionCaracteristiques()
        {
            int valeurPointsCaracteristiques = GetPointsCaracteristiquesByLevel();
            valeurPointsCaracteristiques = valeurPointsCaracteristiques - ((int)numUpDwnPtsCorps.Value + (int)numUpDwnPtsEsprit.Value
                                                                            + (int)numUpDwnPtsRelationnel.Value);
            if (valeurPointsCaracteristiques == 0)
            {
                numUpDwnPtsCorps.Maximum = numUpDwnPtsCorps.Value;
                numUpDwnPtsEsprit.Maximum = numUpDwnPtsEsprit.Value;
                numUpDwnPtsRelationnel.Maximum = numUpDwnPtsRelationnel.Value;
            }
            else
            {
                numUpDwnPtsCorps.Maximum = 70;
                numUpDwnPtsEsprit.Maximum = 70;
                numUpDwnPtsRelationnel.Maximum = 70;
            }

            lblRepartitionCaracteristiques.Text = valeurPointsCaracteristiques.ToString();
        }
        /* COMPETENCES COMBATS
         */
        /// <summary>
        /// Fais le calcul de la répartition des points de compétences de corps
        /// mets à jour le maximum une fois les points de répartition à 0,
        /// et mets à jour le nombre de points restants.
        /// </summary>
        private void CalculRepartitionCompetencesCombats()
        {
            int valeurPointsCompetencesCombat = GetPointsCompetencesCombatByLevel();
            valeurPointsCompetencesCombat = valeurPointsCompetencesCombat - ((int)numUpDwnDexterite.Value + (int)numUpDwnInitiative.Value
                                                                            + (int)numUpDwnDeplacement.Value);

            if (valeurPointsCompetencesCombat == 0)
            {
                numUpDwnDexterite.Maximum = numUpDwnDexterite.Value;
                numUpDwnInitiative.Maximum = numUpDwnInitiative.Value;
                numUpDwnDeplacement.Maximum = numUpDwnDeplacement.Value;
            }
            else
            {
                numUpDwnDexterite.Maximum = 25;
                numUpDwnInitiative.Maximum = 25;
                numUpDwnDeplacement.Maximum = 25;
            }

            lblPtsRestantsRepartitionsCompetencesSpeciales.Text = "Points restants : " + valeurPointsCompetencesCombat.ToString();
        }
        /* COMPETENCES CORPS
         */
        /// <summary>
        /// Fais le calcul de la répartition des points de compétences de corps
        /// mets à jour le maximum une fois les points de répartition à 0,
        /// et mets à jour le nombre de points restants.
        /// </summary>
        private void CalculRepartitionCompetencesCorps()
        {
            int valeurPointsCompetencesCorps = GetPointsCompetencesCorpsByLevel();
            valeurPointsCompetencesCorps = valeurPointsCompetencesCorps - ((int)numUpDwnAgilite.Value + (int)numUpDwnCourse.Value
                                                                            + (int)numUpDwnDiscretion.Value + (int)numUpDwnEquilibre.Value
                                                                            + (int)numUpDwnEscalade.Value + (int)numUpDwnForce.Value
                                                                            + (int)numUpDwnFouilles.Value + (int)numUpDwnLancer.Value
                                                                            + (int)numUpDwnLutte.Value + (int)numUpDwnNatation.Value
                                                                            + (int)numUpDwnReflexes.Value + (int)numUpDwnVigueur.Value);
            if (valeurPointsCompetencesCorps == 0)
            {
                numUpDwnAgilite.Maximum = numUpDwnAgilite.Value;
                numUpDwnCourse.Maximum = numUpDwnCourse.Value;
                numUpDwnDiscretion.Maximum = numUpDwnDiscretion.Value;
                numUpDwnEquilibre.Maximum = numUpDwnEquilibre.Value;
                numUpDwnEscalade.Maximum = numUpDwnEscalade.Value;
                numUpDwnForce.Maximum = numUpDwnForce.Value;
                numUpDwnFouilles.Maximum = numUpDwnFouilles.Value;
                numUpDwnLancer.Maximum = numUpDwnLancer.Value;
                numUpDwnLutte.Maximum = numUpDwnLutte.Value;
                numUpDwnNatation.Maximum = numUpDwnNatation.Value;
                numUpDwnReflexes.Maximum = numUpDwnReflexes.Value;
                numUpDwnVigueur.Maximum = numUpDwnVigueur.Value;
            }
            else
            {
                numUpDwnAgilite.Maximum = 20;
                numUpDwnCourse.Maximum = 20;
                numUpDwnDiscretion.Maximum = 20;
                numUpDwnEquilibre.Maximum = 20;
                numUpDwnEscalade.Maximum = 20;
                numUpDwnForce.Maximum = 20;
                numUpDwnFouilles.Maximum = 20;
                numUpDwnLancer.Maximum = 20;
                numUpDwnLutte.Maximum = 20;
                numUpDwnNatation.Maximum = 20;
                numUpDwnReflexes.Maximum = 20;
                numUpDwnVigueur.Maximum = 20;
            }

            lblRepartitionCompetencesCorps.Text = valeurPointsCompetencesCorps.ToString();
        }
        /* COMPETENCES ESPRIT
         */
        /// <summary>
        /// Fais le calcul de la répartition des points de compétences d'esprit
        /// mets à jour le maximum une fois les points de répartition à 0,
        /// et mets à jour le nombre de points restants.
        /// </summary>
        private void CalculRepartitionCompetencesEsprit()
        {
            int valeurPointsCompetencesEsprit = GetPointsCompetencesEspritByLevel();
            valeurPointsCompetencesEsprit = valeurPointsCompetencesEsprit - ((int)numUpDwnConcentration.Value + (int)numUpDwnEssence.Value
                                                                            + (int)numUpDwnLogique.Value + (int)numUpDwnMemoire.Value
                                                                            + (int)numUpDwnOrientation.Value + (int)numUpDwnPerception.Value
                                                                            + (int)numUpDwnVolonte.Value);
            if (valeurPointsCompetencesEsprit == 0)
            {
                numUpDwnConcentration.Maximum = numUpDwnConcentration.Value;
                numUpDwnEssence.Maximum = numUpDwnEssence.Value;
                numUpDwnLogique.Maximum = numUpDwnLogique.Value;
                numUpDwnMemoire.Maximum = numUpDwnMemoire.Value;
                numUpDwnOrientation.Maximum = numUpDwnOrientation.Value;
                numUpDwnPerception.Maximum = numUpDwnPerception.Value;
                numUpDwnVolonte.Maximum = numUpDwnVolonte.Value;
            }
            else
            {
                numUpDwnConcentration.Maximum = 20;
                numUpDwnEssence.Maximum = 20;
                numUpDwnLogique.Maximum = 20;
                numUpDwnMemoire.Maximum = 20;
                numUpDwnOrientation.Maximum = 20;
                numUpDwnPerception.Maximum = 20;
                numUpDwnVolonte.Maximum = 20;
            }

            lblPtsRestantsRepartitionsCompetencesEsprit.Text = "Points restants : " + valeurPointsCompetencesEsprit.ToString();
        }
        /* COMPETENCES RELATIONNELLES
         */
        /// <summary>
        /// Fais le calcul de la répartition des points de compétences de relationnel
        /// mets à jour le maximum une fois les points de répartition à 0,
        /// et mets à jour le nombre de points restants.
        /// </summary>
        private void CalculRepartitionCompetencesRelationnelles()
        {
            int valeurPointsCompetencesRelationnelles = GetPointsCompetencesRelationnelByLevel();
            valeurPointsCompetencesRelationnelles = valeurPointsCompetencesRelationnelles - ((int)numUpDwnApaisement.Value + (int)numUpDwnCharme.Value
                                                                                            + (int)numUpDwnComedie.Value + (int)numUpDwnCommandement.Value
                                                                                            + (int)numUpDwnIntimidation.Value + (int)numUpDwnPerspicacite.Value
                                                                                            + (int)numUpDwnProvocation.Value + (int)numUpDwnTromperie.Value);
            if (valeurPointsCompetencesRelationnelles == 0)
            {
                numUpDwnApaisement.Maximum = numUpDwnApaisement.Value;
                numUpDwnCharme.Maximum = numUpDwnCharme.Value;
                numUpDwnComedie.Maximum = numUpDwnComedie.Value;
                numUpDwnCommandement.Maximum = numUpDwnCommandement.Value;
                numUpDwnIntimidation.Maximum = numUpDwnIntimidation.Value;
                numUpDwnPerspicacite.Maximum = numUpDwnPerspicacite.Value;
                numUpDwnProvocation.Maximum = numUpDwnProvocation.Value;
                numUpDwnTromperie.Maximum = numUpDwnTromperie.Value;
            }
            else
            {
                numUpDwnApaisement.Maximum = 20;
                numUpDwnCharme.Maximum = 20;
                numUpDwnComedie.Maximum = 20;
                numUpDwnCommandement.Maximum = 20;
                numUpDwnIntimidation.Maximum = 20;
                numUpDwnPerspicacite.Maximum = 20;
                numUpDwnProvocation.Maximum = 20;
                numUpDwnTromperie.Maximum = 20;
            }

            lblPtsRestantsRepartitionsCompetencesRelationnelles.Text = "Points restants : " + valeurPointsCompetencesRelationnelles.ToString();
        }

        private void CalculRepartitionSpecialites()
        {
            int valeurPointsSpecialites = pointsSpecialites;
            int count = 0;

            foreach (TabPage pages in tbCtrlSpecialites.TabPages)
            {
                /// Je récupère le FlowLayoutPanel de la page sinon impossible
                /// d'accéder aux NumericUpDown
                FlowLayoutPanel flpPage = (FlowLayoutPanel)pages.Controls[0];

                Console.WriteLine("ENTREE DANS LA PREMIERE BOUCLE POUR PARCOURIR LES PAGES");

                foreach (Control ctrl in flpPage.Controls)
                {
                    Console.WriteLine("ENTREE DANS BOUCLE DE VERIFICATION DES CONTROLS");

                    /// Pareil, je ne peux pas accéder aux NumericUpDown
                    /// sans passer par les TableLayoutPanel
                    if (ctrl is TableLayoutPanel tlp)
                    {
                        foreach (Control control in tlp.Controls)
                        {
                            Console.WriteLine("ENTREE DANS BOUCLE LORSQU'ON A TROUVE UN NUMERICUPDOWN");

                            if (control is NumericUpDown nud)
                                count += (int)nud.Value;
                        }
                    }
                }
            }

            valeurPointsSpecialites = valeurPointsSpecialites - count;

            /// Même logique de déplacement dans les boucles appliquée ici
            /// sinon je n'ai pas accès aux NumericUpDown
            if (valeurPointsSpecialites == 0)
            {
                foreach (TabPage pages in tbCtrlSpecialites.TabPages)
                {
                    /// Je récupère le FlowLayoutPanel de la page sinon impossible
                    /// d'accéder aux NumericUpDown
                    FlowLayoutPanel flpPage = (FlowLayoutPanel)pages.Controls[0];

                    foreach (Control ctrl in flpPage.Controls)
                    {

                        /// Pareil, je ne peux pas accéder aux NumericUpDown
                        /// sans passer par les TableLayoutPanel
                        if (ctrl is TableLayoutPanel tlp)
                        {
                            foreach (Control control in tlp.Controls)
                            {

                                if (control is NumericUpDown nud)
                                {
                                    nud.Maximum = nud.Value;
                                }
                            }
                        }
                    }
                }
            }
            else
            {
                foreach (TabPage pages in tbCtrlSpecialites.TabPages)
                {
                    /// Je récupère le FlowLayoutPanel de la page sinon impossible
                    /// d'accéder aux NumericUpDown
                    FlowLayoutPanel flpPage = (FlowLayoutPanel)pages.Controls[0];

                    foreach (Control ctrl in flpPage.Controls)
                    {

                        /// Pareil, je ne peux pas accéder aux NumericUpDown
                        /// sans passer par les TableLayoutPanel
                        if (ctrl is TableLayoutPanel tlp)
                        {
                            foreach (Control control in tlp.Controls)
                            {

                                if (control is NumericUpDown nud)
                                {
                                    nud.Maximum = 100;
                                }
                            }
                        }
                    }
                }
            }

            lblPtsRepartitionSpecialites.Text = "Points restants à répartir : " + valeurPointsSpecialites;
        }

        private void CalculRepartitionPointsClasse()
        {
            int niveau = (int)nudNiveau.Value;
            double multiplicateur = 0.0;

            switch (cbBxTaille.SelectedItem.ToString())
            {
                case "Minuscule":
                    multiplicateur = 0.6;
                    break;
                case "Petit":
                    multiplicateur = 1;
                    break;
                case "Moyen":
                    multiplicateur = 1;
                    break;
                case "Grand":
                    multiplicateur = 1.5;
                    break;
                case "Très grand":
                    multiplicateur = 2;
                    break;
                case "Gigantesque":
                    multiplicateur = 3;
                    break;
                default:
                    multiplicateur = 2;
                    Console.WriteLine("Pas de bonne taille !");
                    break;
            }

            int ptsRepartitionSortsAptitudes = (int)(pointsRepartitionsSortsAptitudes[niveau - 1] * multiplicateur);

            int valeurPointsRestants = ptsRepartitionSortsAptitudes - ((int)nudRepartitionPointSortsAptitudes.Value);

            lblPointsRepartitionSortAptitude.Text = "Points restants : " + valeurPointsRestants.ToString();
        }
        /// <summary>
        /// Ajoute dynamiquement à chaque page de "tbCtrlArmes" les noms des armes possibles d'acheter.
        /// </summary>
        private void DisplayArmesName()
        {
            foreach (TabPage page in tbCtrlArmes.TabPages)
            {
                string pageText = page.Text;

                List<string> nameArme = Controller.ArmesController.GetArmeNamesByType(pageText);

                FlowLayoutPanel flp = page.Controls
                    .OfType<FlowLayoutPanel>()
                    .First();

                foreach (string name in nameArme)
                {
                    flp.Controls.Add(CreateArmeRow(name));
                }
            }
        }

        /// <summary>
        /// Ajoute dynamiquement à chaque page de "tbCtrlArmures" les noms des armures possibles d'acheter.
        /// </summary>
        private void DisplayArmuresName()
        {
            foreach (TabPage page in tbCtrlArmures.TabPages)
            {
                string pageText = page.Text;

                List<string> nameArmure = Controller.ArmuresController.GetArmureNamesByType(pageText);

                FlowLayoutPanel flp = page.Controls
                    .OfType<FlowLayoutPanel>()
                    .First();

                foreach (string name in nameArmure)
                {
                    flp.Controls.Add(CreateArmureRow(name));
                }
            }
        }
        private void DisplayObjetsName()
        {
            foreach (TabPage page in tcObjets.TabPages)
            {
                string pageText = page.Text;

                List<string> nameObjet = Controller.ObjetsController.GetObjetNameByType(pageText);

                FlowLayoutPanel flp = page.Controls
                    .OfType<FlowLayoutPanel>()
                    .First();

                foreach (string name in nameObjet)
                {
                    flp.Controls.Add(CreateObjetRow(name));
                }
            }
        }
        private void DisplayAttributesName()
        {
            foreach (TabPage page in tbCtrlAttribut.TabPages)
            {
                string pageText = page.Text;

                List<string> nameAttribute = Controller.NewAttributsController.GetAttributesNameByType(pageText);

                FlowLayoutPanel flp = page.Controls
                    .OfType<FlowLayoutPanel>()
                    .First();

                foreach (string name in nameAttribute)
                {
                    flp.Controls.Add(CreateAttributeRow(name));
                }
            }
        }
        /// <summary>
        /// Créer dynamiquement un Panel dans lequel sont stockés
        /// toutes les données pour acheter ou se renseigner sur une arme.
        /// </summary>
        /// <param name="nomArme">
        /// Le nom de l'arme dont il faut se renseigner ou acheter
        /// </param>
        /// <returns>
        /// Le panel avec toutes les informations de l'arme.
        /// </returns>
        private FlowLayoutPanel CreateArmeRow(string nomArme)
        {
            /// Création des Controls
            /// 
            FlowLayoutPanel panel = new FlowLayoutPanel
            {
                Height = 28,
                Width = 500,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(5, 2, 5, 2)
            };

            LinkLabel link = new LinkLabel
            {
                Text = nomArme,
                AutoSize = true
            };

            NumericUpDown nud = new NumericUpDown
            {
                Width = 45,
                Minimum = 0,
                Maximum = 99
            };

            Button btn = new Button
            {
                Text = "Acheter",
                AutoSize = true
            };

            /// Association des données
            /// 
            link.Tag = nomArme;
            btn.Tag = nud;

            /// Events
            /// 
            link.LinkClicked += (sender, e) =>
            {
                FormArmes formArmes = new FormArmes();

                formArmes.ArmeValues = Controller.ArmesController.GetArmeInformationsByName(nomArme);

                formArmes.Show();
            };

            btn.Click += (sender, e) =>
            {
                double poids = double.Parse(Controller.ArmesController.GetArmeWeightByName(nomArme));
                int qte = (int)nud.Value;

                if (qte <= 0)
                {
                    MessageBox.Show("Veuillez sélectionner une quantité supérieure à 0");
                    return;
                }
                else
                {
                    chkLBxArmesInventaire.Items.Add(nomArme + ";" + qte);
                }
            };

            /// Ajout des Controls dans le Panel
            /// et return
            /// 
            panel.Controls.Add(link);
            panel.Controls.Add(nud);
            panel.Controls.Add(btn);

            return panel;
        }

        private FlowLayoutPanel CreateArmureRow(string nomArmure)
        {
            /// Création des Controls
            /// 
            FlowLayoutPanel panel = new FlowLayoutPanel
            {
                Height = 28,
                Width = 500,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(5, 2, 5, 2)
            };

            LinkLabel link = new LinkLabel
            {
                Text = nomArmure,
                AutoSize = true
            };

            NumericUpDown nud = new NumericUpDown
            {
                Width = 45,
                Minimum = 0,
                Maximum = 99
            };

            Button btn = new Button
            {
                Text = "Acheter",
                AutoSize = true
            };

            /// Association des données
            /// 
            link.Tag = nomArmure;
            btn.Tag = nud;

            /// Events
            /// 
            link.LinkClicked += (sender, e) =>
            {
                FormArmures formArmure = new FormArmures();

                formArmure.ArmureValues = Controller.ArmuresController.GetArmureInformationsByName(nomArmure);

                formArmure.Show();
            };

            btn.Click += (sender, e) =>
            {
                double poids = double.Parse(Controller.ArmuresController.GetArmureWeightByName(nomArmure));
                int qte = (int)nud.Value;

                if (qte <= 0)
                {
                    MessageBox.Show("Veuillez sélectionner une quantité supérieure à 0");
                    return;
                }
                else
                {
                    chkLBxArmuresInventaire.Items.Add(nomArmure + ";" + qte);
                }
            };

            /// Ajout des Controls dans le Panel
            /// et return
            /// 
            panel.Controls.Add(link);
            panel.Controls.Add(nud);
            panel.Controls.Add(btn);

            return panel;
        }
        private FlowLayoutPanel CreateObjetRow(string nomObjet)
        {
            /// Création des Controls
            /// 
            FlowLayoutPanel panel = new FlowLayoutPanel
            {
                Height = 28,
                Width = 500,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(5, 2, 5, 2)
            };

            LinkLabel link = new LinkLabel
            {
                Text = nomObjet,
                AutoSize = true
            };

            NumericUpDown nud = new NumericUpDown
            {
                Width = 45,
                Minimum = 0,
                Maximum = 99
            };

            Button btn = new Button
            {
                Text = "Acheter",
                AutoSize = true
            };

            /// Association des données
            /// 
            link.Tag = nomObjet;
            btn.Tag = nud;

            /// Events
            /// 
            link.LinkClicked += (sender, e) =>
            {
                FormObjets formObjets = new FormObjets();

                formObjets.ObjetValues = Controller.ObjetsController.GetObjetInformationsByName(nomObjet);

                formObjets.Show();
            };

            btn.Click += (sender, e) =>
            {
                double poids = double.Parse(Controller.ObjetsController.GetObjetWeightByName(nomObjet));

                int qte = (int)nud.Value;

                if (qte <= 0)
                {
                    MessageBox.Show("Veuillez sélectionner une quantité supérieure à 0");
                    return;
                }
                else
                {
                    chkLBxObjetsInventaire.Items.Add(nomObjet + ";" + qte);
                }
            };

            /// Ajout des Controls dans le Panel
            /// et return
            /// 
            panel.Controls.Add(link);
            panel.Controls.Add(nud);
            panel.Controls.Add(btn);

            return panel;
        }
        private FlowLayoutPanel CreateAttributeRow(string nomAttribut)
        {
            /// Création des Controls
            /// 
            FlowLayoutPanel panel = new FlowLayoutPanel
            {
                Height = 28,
                Width = 500,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(5, 2, 5, 2)
            };

            LinkLabel link = new LinkLabel
            {
                Text = nomAttribut,
                AutoSize = true
            };

            Button btn = new Button
            {
                Text = "Ajouter",
                AutoSize = true
            };

            /// Association des données
            /// 
            link.Tag = nomAttribut;
            btn.Tag = nomAttribut;

            /// Events
            /// 
            link.LinkClicked += (sender, e) =>
            {
                FormAttributs formAttributs = new FormAttributs();

                formAttributs.AttributesValues = Controller.NewAttributsController.GetAttributesInformationsByName(nomAttribut);

                formAttributs.Show();
            };

            btn.Click += (sender, e) =>
            {
                chkLBxAttributesPersonnages.Items.Add(nomAttribut);
            };

            /// Ajout des Controls dans le Panel
            /// et return
            /// 
            panel.Controls.Add(link);
            panel.Controls.Add(btn);

            return panel;
        }
        private void CreatePersonnageFichePDF()
        {
            Document doc = new Document(PageSize.A4, 36, 36, 36, 36);
            PdfWriter.GetInstance(doc, new FileStream(
                ".\\Fiches\\" + txtBoxNom.Text + ".pdf", FileMode.Create));

            doc.Open();

            /* ============================
             * INFORMATIONS GÉNÉRALES
             * ============================ */

            doc.Add(CreateSectionTitle("INFORMATIONS GÉNÉRALES"));
            doc.Add(CreateTextBlock("Nom : " + txtBoxNom.Text +
                                    "    Prénom : " + txtBoxPrenom.Text));
            doc.Add(CreateTextBlock("Race : " + TxtBoxRace.Text +
                                    "    Sexe : " + txtBxSexe.Text));
            doc.Add(CreateTextBlock("Taille : " + cbBxTaille.SelectedItem +
                                    "    Niveau : " + nudNiveau.Value));

            /* ============================
             * POINTS
             * ============================ */

            doc.Add(CreateSectionTitle("POINTS DE VIE"));
            doc.Add(CreateSimple2ColTable(
                "Actuel", "Total",
                numUpDwnPtsVie.Value.ToString(),
                numUpDwnPtsVie.Value.ToString()));

            doc.Add(CreateSectionTitle("POINTS D'ÉNERGIE"));
            doc.Add(CreateSimple2ColTable(
                "Actuel", "Total",
                numUpDwnPtsEnergie.Value.ToString(),
                numUpDwnPtsEnergie.Value.ToString()));

            /* ============================
             * MONNAIE / POIDS
             * ============================ */

            doc.Add(CreateSectionTitle("MONNAIE"));
            doc.Add(CreateSimple3ColTable(
                "PO", "PA", "PC",
                nudPieceOr.Value.ToString(),
                nudPieceArgent.Value.ToString(),
                nudPieceCuivre.Value.ToString()));

            doc.Add(CreateSectionTitle("POIDS"));
            doc.Add(CreateSimple3ColTable(
                "Transporté", "Total", "Surcharge",
                nudPoidsPorte.Value.ToString(),
                nudPoidsMaximal.Value.ToString(),
                nudPoidsSurchage.Value.ToString()));

            /* ============================
             * TEXTE LIBRE
             * ============================ */

            doc.Add(CreateSectionTitle("LANGUES PARLÉE(S)"));
            doc.Add(CreateTextBlock(txtBxLanguesParlees.Text));

            doc.Add(CreateSectionTitle("HISTOIRE"));
            doc.Add(CreateTextBlock(rtbHistoire.Text));

            doc.Add(CreateSectionTitle("DESCRIPTION PHYSIQUE"));
            doc.Add(CreateTextBlock(rchTxtBxDescriptionPhysique.Text));

            doc.Add(CreateSectionTitle("OBJECTIFS"));
            doc.Add(CreateTextBlock("Objectif mineur : " + txtBxObjctfMineur.Text));
            doc.Add(CreateTextBlock("Objectif moyen : " + txtBxObjctfMoyen.Text));
            doc.Add(CreateTextBlock("Objectif majeur : " + txtBxObjctfMajeur.Text));

            /* ============================
             * ATTRIBUTS
             * ============================ */

            doc.NewPage();
            doc.Add(CreateSectionTitle("ATTRIBUTS"));

            PdfPTable tableAttribut = new PdfPTable(3);
            tableAttribut.WidthPercentage = 100;
            tableAttribut.SpacingAfter = 12f;
            tableAttribut.DefaultCell.Padding = 5f;

            tableAttribut.AddCell("Nom");
            tableAttribut.AddCell("Effets");
            tableAttribut.AddCell("Type");

            foreach (object item in chkLBxAttributesPersonnages.Items)
            {
                string nom = item.ToString();
                tableAttribut.AddCell(nom);
                tableAttribut.AddCell(
                    Controller.NewAttributsController.GetAttributeEffectByName(nom));
                tableAttribut.AddCell(
                    Controller.NewAttributsController.GetAttributeTypeByName(nom));
            }

            doc.Add(tableAttribut);

            /* ============================
             * SORTS & APTITUDES
             * ============================ */

            doc.Add(CreateSectionTitle("SORTS ET APTITUDES"));

            foreach (Control ctrl in flpSortsAptitudesPersonnages.Controls)
            {
                Label label = ctrl as Label;
                if (label == null)
                    continue;

                string nom = label.Text;

                Dictionary<string, string> aptitude =
                    Controller.NewAptitudesController
                        .GetAptitudeInformationsByName(nom);

                if (string.IsNullOrWhiteSpace(aptitude["Domaine"]))
                {
                    Dictionary<string, string> sort =
                        Controller.SortsController
                            .GetSortInformationsByName(nom);

                    doc.Add(CreateSortTable(sort));
                }
                else
                {
                    doc.Add(CreateAptitudeTable(aptitude));
                }
            }

            /* ============================
             * ÉQUIPEMENTS
             * ============================ */

            doc.NewPage();
            doc.Add(CreateSectionTitle("ÉQUIPEMENTS"));

            // ARMES
            foreach (object item in chkLBxArmesInventaire.Items)
            {
                string[] split = item.ToString().Split(';');
                doc.Add(CreateTextBlock("Quantité : " + split[1]));

                Dictionary<string, string> arme =
                    Controller.ArmesController
                        .GetArmeInformationsByName(split[0]);

                doc.Add(CreateGenericEquipmentTable(arme, "Effet"));
            }

            // ARMURES
            foreach (object item in chkLBxArmuresInventaire.Items)
            {
                string[] split = item.ToString().Split(';');
                doc.Add(CreateTextBlock("Quantité : " + split[1]));

                Dictionary<string, string> armure =
                    Controller.ArmuresController
                        .GetArmureInformationsByName(split[0]);

                doc.Add(CreateGenericEquipmentTable(armure, "Effets"));
            }

            // OBJETS
            foreach (object item in chkLBxObjetsInventaire.Items)
            {
                string[] split = item.ToString().Split(';');
                doc.Add(CreateTextBlock("Quantité : " + split[1]));

                Dictionary<string, string> objet =
                    Controller.ObjetsController
                        .GetObjetInformationsByName(split[0]);

                doc.Add(CreateGenericEquipmentTable(objet, "Effet"));
            }

            doc.Close();
        }

        private PdfPTable CreateSimple2ColTable(
    string header1, string header2,
    string value1, string value2)
        {
            PdfPTable table = new PdfPTable(2);
            table.WidthPercentage = 100;
            table.SpacingBefore = 6f;
            table.SpacingAfter = 10f;
            table.DefaultCell.Padding = 5f;

            var headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10);
            var valueFont = FontFactory.GetFont(FontFactory.HELVETICA, 10);

            PdfPCell h1 = new PdfPCell(new Phrase(header1, headerFont))
            {
                BackgroundColor = new BaseColor(240, 240, 240),
                HorizontalAlignment = Element.ALIGN_CENTER
            };
            PdfPCell h2 = new PdfPCell(new Phrase(header2, headerFont))
            {
                BackgroundColor = new BaseColor(240, 240, 240),
                HorizontalAlignment = Element.ALIGN_CENTER
            };

            table.AddCell(h1);
            table.AddCell(h2);

            table.AddCell(new PdfPCell(new Phrase(value1, valueFont))
            {
                HorizontalAlignment = Element.ALIGN_CENTER
            });
            table.AddCell(new PdfPCell(new Phrase(value2, valueFont))
            {
                HorizontalAlignment = Element.ALIGN_CENTER
            });

            return table;
        }
        private PdfPTable CreateSimple3ColTable(
    string header1, string header2, string header3,
    string value1, string value2, string value3)
        {
            PdfPTable table = new PdfPTable(3);
            table.WidthPercentage = 100;
            table.SpacingBefore = 6f;
            table.SpacingAfter = 10f;
            table.DefaultCell.Padding = 5f;

            var headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10);
            var valueFont = FontFactory.GetFont(FontFactory.HELVETICA, 10);

            table.AddCell(new PdfPCell(new Phrase(header1, headerFont))
            {
                BackgroundColor = new BaseColor(240, 240, 240),
                HorizontalAlignment = Element.ALIGN_CENTER
            });
            table.AddCell(new PdfPCell(new Phrase(header2, headerFont))
            {
                BackgroundColor = new BaseColor(240, 240, 240),
                HorizontalAlignment = Element.ALIGN_CENTER
            });
            table.AddCell(new PdfPCell(new Phrase(header3, headerFont))
            {
                BackgroundColor = new BaseColor(240, 240, 240),
                HorizontalAlignment = Element.ALIGN_CENTER
            });

            table.AddCell(new PdfPCell(new Phrase(value1, valueFont))
            {
                HorizontalAlignment = Element.ALIGN_CENTER
            });
            table.AddCell(new PdfPCell(new Phrase(value2, valueFont))
            {
                HorizontalAlignment = Element.ALIGN_CENTER
            });
            table.AddCell(new PdfPCell(new Phrase(value3, valueFont))
            {
                HorizontalAlignment = Element.ALIGN_CENTER
            });

            return table;
        }

        private Paragraph CreateSectionTitle(string text)
        {
            var font = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 14);

            Paragraph p = new Paragraph(text, font);
            p.SpacingBefore = 16f;
            p.SpacingAfter = 10f;

            return p;
        }
        private Paragraph CreateTextBlock(string text)
        {
            var font = FontFactory.GetFont(FontFactory.HELVETICA, 10);

            Paragraph p = new Paragraph(text, font);
            p.SpacingBefore = 4f;
            p.SpacingAfter = 6f;

            return p;
        }
        private PdfPTable CreateAptitudeTable(Dictionary<string, string> aptitude)
        {
            PdfPTable table = new PdfPTable(2);
            table.WidthPercentage = 100;
            table.SpacingBefore = 10f;
            table.SpacingAfter = 14f;
            table.DefaultCell.Padding = 5f;

            iTextSharp.text.Font titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 14);
            iTextSharp.text.Font labelFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10);
            iTextSharp.text.Font valueFont = FontFactory.GetFont(FontFactory.HELVETICA, 10);

            // ===== TITRE =====
            string titre = aptitude["Nom"];

            PdfPCell titleCell = new PdfPCell(new Phrase(titre, titleFont))
            {
                Colspan = 2,
                HorizontalAlignment = Element.ALIGN_CENTER,
                Padding = 6f
            };
            table.AddCell(titleCell);

            // ===== LIGNES DYNAMIQUES =====
            foreach (var kvp in aptitude)
            {
                if (kvp.Key == "Nom" || kvp.Key == "Effets")
                    continue;

                if (string.IsNullOrWhiteSpace(kvp.Value))
                    continue;

                table.AddCell(new PdfPCell(new Phrase(kvp.Key + " :", labelFont)));
                table.AddCell(new PdfPCell(new Phrase(kvp.Value, valueFont)));
            }

            // ===== EFFETS (pleine largeur) =====
            if (aptitude.ContainsKey("Effets"))
            {
                PdfPCell effetCell = new PdfPCell(
                    new Phrase("Effet(s) : " + aptitude["Effets"], valueFont)
                )
                {
                    Colspan = 2,
                    Padding = 6f
                };

                table.AddCell(effetCell);
            }

            return table;
        }
        private PdfPTable CreateSortTable(Dictionary<string, string> sort)
        {
            PdfPTable table = new PdfPTable(2);
            table.WidthPercentage = 100;
            table.SpacingBefore = 10f;
            table.SpacingAfter = 14f;
            table.DefaultCell.Padding = 5f;

            iTextSharp.text.Font titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 14);
            iTextSharp.text.Font labelFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10);
            iTextSharp.text.Font valueFont = FontFactory.GetFont(FontFactory.HELVETICA, 10);
            iTextSharp.text.Font italicFont = FontFactory.GetFont(FontFactory.HELVETICA_OBLIQUE, 10);

            // ===== TITRE =====
            PdfPCell titleCell = new PdfPCell(
                new Phrase(sort["Nom"], titleFont)
            )
            {
                Colspan = 2,
                HorizontalAlignment = Element.ALIGN_CENTER,
                Padding = 6f
            };
            table.AddCell(titleCell);

            // ===== LIGNES DYNAMIQUES =====
            foreach (var kvp in sort)
            {
                if (kvp.Key == "Nom" || kvp.Key == "Effets")
                    continue;

                if (string.IsNullOrWhiteSpace(kvp.Value))
                    continue;

                iTextSharp.text.Font valueFontUsed =
                    kvp.Key == "Intentions magiques"
                    ? italicFont
                    : valueFont;

                table.AddCell(new PdfPCell(
                    new Phrase(kvp.Key + " :", labelFont)
                ));

                table.AddCell(new PdfPCell(
                    new Phrase(kvp.Value, valueFontUsed)
                ));
            }

            // ===== EFFETS =====
            PdfPCell effetCell = new PdfPCell(
                new Phrase("Effet(s) : " + sort["Effets"], valueFont)
            )
            {
                Colspan = 2,
                Padding = 6f
            };

            table.AddCell(effetCell);

            return table;
        }
        private PdfPTable CreateArmeTable(Dictionary<string, string> arme)
        {
            PdfPTable table = new PdfPTable(2);
            table.WidthPercentage = 100;
            table.SpacingBefore = 10f;

            iTextSharp.text.Font titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 14);
            iTextSharp.text.Font labelFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10);
            iTextSharp.text.Font valueFont = FontFactory.GetFont(FontFactory.HELVETICA, 10);

            // Titre
            table.AddCell(new PdfPCell(new Phrase(arme["Nom"], titleFont))
            {
                Colspan = 2,
                HorizontalAlignment = Element.ALIGN_CENTER,
                Padding = 6f
            });

            foreach (var kvp in arme)
            {
                if (kvp.Key == "Nom" || kvp.Key == "Effet")
                    continue;

                if (string.IsNullOrWhiteSpace(kvp.Value))
                    continue;

                table.AddCell(new PdfPCell(new Phrase(kvp.Key + " :", labelFont)));
                table.AddCell(new PdfPCell(new Phrase(kvp.Value, valueFont)));
            }

            if (arme.ContainsKey("Effet"))
            {
                table.AddCell(new PdfPCell(
                    new Phrase("Effet : " + arme["Effet"], valueFont))
                {
                    Colspan = 2,
                    Padding = 6f
                });
            }

            return table;
        }
        private PdfPTable CreateArmureTable(Dictionary<string, string> armure)
        {
            PdfPTable table = new PdfPTable(2);
            table.WidthPercentage = 100;
            table.SpacingBefore = 10f;

            iTextSharp.text.Font titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 14);
            iTextSharp.text.Font labelFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10);
            iTextSharp.text.Font valueFont = FontFactory.GetFont(FontFactory.HELVETICA, 10);

            table.AddCell(new PdfPCell(new Phrase(armure["Nom"], titleFont))
            {
                Colspan = 2,
                HorizontalAlignment = Element.ALIGN_CENTER,
                Padding = 6f
            });

            foreach (var kvp in armure)
            {
                if (kvp.Key == "Nom" || kvp.Key == "Effets")
                    continue;

                if (string.IsNullOrWhiteSpace(kvp.Value))
                    continue;

                table.AddCell(new PdfPCell(new Phrase(kvp.Key + " :", labelFont)));
                table.AddCell(new PdfPCell(new Phrase(kvp.Value, valueFont)));
            }

            if (armure.ContainsKey("Effets"))
            {
                table.AddCell(new PdfPCell(
                    new Phrase("Effet(s) : " + armure["Effets"], valueFont))
                {
                    Colspan = 2,
                    Padding = 6f
                });
            }

            return table;
        }
        private PdfPTable CreateObjetTable(Dictionary<string, string> objet)
        {
            PdfPTable table = new PdfPTable(2);
            table.WidthPercentage = 100;
            table.SpacingBefore = 10f;

            iTextSharp.text.Font titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 14);
            iTextSharp.text.Font labelFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10);
            iTextSharp.text.Font valueFont = FontFactory.GetFont(FontFactory.HELVETICA, 10);

            table.AddCell(new PdfPCell(new Phrase(objet["Nom"], titleFont))
            {
                Colspan = 2,
                HorizontalAlignment = Element.ALIGN_CENTER,
                Padding = 6f
            });

            foreach (var kvp in objet)
            {
                if (kvp.Key == "Nom" || kvp.Key == "Effet")
                    continue;

                if (string.IsNullOrWhiteSpace(kvp.Value))
                    continue;

                table.AddCell(new PdfPCell(new Phrase(kvp.Key + " :", labelFont)));
                table.AddCell(new PdfPCell(new Phrase(kvp.Value, valueFont)));
            }

            if (objet.ContainsKey("Effet"))
            {
                table.AddCell(new PdfPCell(
                    new Phrase("Effet : " + objet["Effet"], valueFont))
                {
                    Colspan = 2,
                    Padding = 6f
                });
            }

            return table;
        }
        private PdfPTable CreateGenericEquipmentTable(Dictionary<string, string> data, string keyEffet)
        {
            PdfPTable table = new PdfPTable(2);
            table.WidthPercentage = 100;
            table.SpacingBefore = 10f;
            table.SpacingAfter = 14f;
            table.DefaultCell.Padding = 5f;

            var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 14);
            var labelFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10);
            var valueFont = FontFactory.GetFont(FontFactory.HELVETICA, 10);

            PdfPCell titleCell = new PdfPCell(new Phrase(data["Nom"], titleFont))
            {
                Colspan = 2,
                HorizontalAlignment = Element.ALIGN_CENTER,
                Padding = 6f,
                BackgroundColor = new BaseColor(220, 220, 220),
                BorderWidthBottom = 1.5f
            };
            table.AddCell(titleCell);

            foreach (var kvp in data)
            {
                if (kvp.Key == "Nom" || kvp.Key == keyEffet) continue;
                if (string.IsNullOrWhiteSpace(kvp.Value)) continue;

                PdfPCell label = new PdfPCell(new Phrase(kvp.Key + " :", labelFont))
                {
                    BackgroundColor = new BaseColor(240, 240, 240),
                    Padding = 5f
                };

                PdfPCell value = new PdfPCell(new Phrase(kvp.Value, valueFont))
                {
                    Padding = 5f
                };

                table.AddCell(label);
                table.AddCell(value);
            }

            if (data.ContainsKey(keyEffet))
            {
                table.AddCell(new PdfPCell(
                    new Phrase("Effet(s) : " + data[keyEffet], valueFont))
                {
                    Colspan = 2,
                    Padding = 6f
                });
            }

            return table;
        }

        private string BuildHtml()
        {
            var sb = new StringBuilder();

            // ===== INFOS DE BASE =====
            sb.AppendLine("<p>");
            sb.AppendFormat(
                "<strong>Race :</strong> {0}&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;" +
                "<strong>Sexe :</strong> {1}&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;" +
                "<strong>Taille :</strong> {2}&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;" +
                "<strong>Niveau :</strong> {3}",
                TxtBoxRace.Text,
                txtBxSexe.Text,
                cbBxTaille.Text,
                nudNiveau.Value
            );
            sb.AppendLine("</p>");

            sb.AppendFormat(
                "<p><strong>Points d'objectifs restants :</strong> {0}</p>",
                0
            );

            // ===== MONNAIE =====
            sb.AppendLine(@"
                    <table>
                        <thead>
                            <tr>
                                <th style='text-align:center;'>Devise</th>
                                <th style='text-align:center;'>Or</th>
                                <th style='text-align:center;'>Argent</th>
                                <th style='text-align:center;'>Cuivre</th>
                            </tr>
                        </thead>
                        <tbody>
                            <tr>
                                <td style='text-align:center;'>Besants</td>
                                <td style='text-align:center;'>" + nudPieceOr.Value + @"</td>
                                <td style='text-align:center;'>" + nudPieceArgent.Value + @"</td>
                                <td style='text-align:center;'>" + nudPieceCuivre.Value + @"</td>
                            </tr>
                        </tbody>
                    </table>");

            // ===== POIDS =====
            sb.AppendLine(@"
                    <table>
                        <thead>
                            <tr>
                                <th style='text-align:center;'>Poids transporté</th>
                                <th style='text-align:center;'>Poids maximal</th>
                                <th style='text-align:center;'>Surcharge</th>
                            </tr>
                        </thead>
                        <tbody>
                            <tr>
                                <td style='text-align:center;'>" + nudPoidsPorte.Value.ToString() + @"</td>
                                <td style='text-align:center;'>" + nudPoidsMaximal.Value.ToString() + @"</td>
                                <td style='text-align:center;'>" + nudPoidsSurchage.Value.ToString() + @"</td>
                            </tr>
                        </tbody>
                    </table>");

            // =============================
            // ZONES DE TOUCHER
            // =============================
            sb.AppendLine("<h3>Zones de toucher</h3>");
            sb.AppendLine(@"
                        <table>
                            <thead>
                                <tr>
                                    <th style='text-align:center;'>Nom</th>
                                    <th style='text-align:center;'>Zone</th>
                                    <th style='text-align:center;'>Base</th>
                                    <th style='text-align:center;'>Armure</th>
                                    <th style='text-align:center;'>Total</th>
                                </tr>
                            </thead>
                            <tbody>
                                <tr>
                                    <td style='text-align:center;'>Tête</td>
                                    <td style='text-align:center;'>
                                        <p>Très sensible (1.5)<br>Petite</p>
                                    </td>
                                    <td style='text-align:center;'>55%</td>
                                    <td style='text-align:center;'>15</td>
                                    <td style='text-align:center;'>40%</td>
                                </tr>
                                <tr>
                                    <td style='text-align:center;'>Buste</td>
                                    <td style='text-align:center;'>
                                        <p>Normal (1.0)<br>Moyenne</p>
                                    </td>
                                    <td style='text-align:center;'>83%</td>
                                    <td style='text-align:center;'>?</td>
                                    <td style='text-align:center;'>83%</td>
                                </tr>
                                <tr>
                                    <td style='text-align:center;'>Gants</td>
                                    <td style='text-align:center;'>
                                        <p>Sensible (1.3)<br>Petite</p>
                                    </td>
                                    <td style='text-align:center;'>64%</td>
                                    <td style='text-align:center;'>?</td>
                                    <td style='text-align:center;'>64%</td>
                                </tr>
                                <tr>
                                    <td style='text-align:center;'>Jambes</td>
                                    <td style='text-align:center;'>
                                        <p>Peu sensible (1.1)<br>Moyenne</p>
                                    </td>
                                    <td style='text-align:center;'>75%</td>
                                    <td style='text-align:center;'>?</td>
                                    <td style='text-align:center;'>75%</td>
                                </tr>
                                <tr>
                                    <td style='text-align:center;'>Pieds</td>
                                    <td style='text-align:center;'>
                                        <p>Sensible (1.3)<br>Petite</p>
                                    </td>
                                    <td style='text-align:center;'>64%</td>
                                    <td style='text-align:center;'>?</td>
                                    <td style='text-align:center;'>64%</td>
                                </tr>
                            </tbody>
                        </table>
                        ");

            // ===== ONGLETs =====
            sb.AppendLine(@"
            <nav class='sheet-tabs tabs' data-group='custom'>
                <p>
                    <a class='item' data-tab='infos'>Informations générales</a>
                    <a class='item' data-tab='caracteristiques'>Caractéristiques et compétences</a>
                    <a class='item' data-tab='sorts'>Sorts et aptitudes</a>
                    <a class='item' data-tab='equipements'>Équipements</a>
                </p>
            </nav>

            <section>");

            sb.AppendLine("<div class='tab' data-group='custom' data-tab='infos'>");
            sb.AppendLine(BuildInformationsGeneralesHtml());
            sb.AppendLine("</div>");

            sb.AppendLine("<div class='tab' data-group='custom' data-tab='caracteristiques'>");
            sb.AppendLine(BuildCaracteristiquesHtml());
            sb.AppendLine("</div>");

            sb.AppendLine("<div class='tab' data-group='custom' data-tab='sorts'>");
            sb.AppendLine(BuildSortsHtml());
            sb.AppendLine("</div>");

            sb.AppendLine("<div class='tab' data-group='custom' data-tab='equipements'>");
            sb.AppendLine(BuildEquipementsHtml());
            sb.AppendLine("</div>");

            sb.AppendLine("</section>");

            sb.AppendLine("<h1>Notes</h1>");
            sb.AppendLine("<p></p>");

            return sb.ToString();
        }

        private string BuildInformationsGeneralesHtml()
        {
            var sb = new StringBuilder();
            Dictionary<string, string> attribut = new Dictionary<string, string>();

            // =============================
            // ATTRIBUTS
            // =============================
            sb.AppendLine("<h2>Attributs</h2>");
            sb.AppendLine(@"
            <table>
                <thead>
                    <tr>
                        <th style='text-align:center;'>Nom</th>
                        <th style='text-align:center;'>Effets</th>
                        <th style='text-align:center;'>Type</th>
                    </tr>
                </thead>
                <tbody>
            ");

            foreach (var item in chkLBxAttributesPersonnages.Items)
            {
                string nom = item.ToString();

                attribut = Controller.NewAttributsController.GetAttributesInformationsByName(nom);

                sb.AppendLine("<tr>");
                sb.AppendFormat("<td style='text-align:center;'>{0}</td>", attribut["Nom"]);
                sb.AppendFormat("<td style='text-align:center;'>{0}</td>", attribut["Effet"]);
                sb.AppendFormat("<td style='text-align:center;'>{0}</td>", attribut["Type"]);
                sb.AppendLine("</tr>");
            }
            sb.AppendLine("</tbody></table>");

            // =============================
            // LANGUES
            // =============================
            sb.AppendLine("<h2>Langues parlées</h2>");
            sb.AppendFormat("<p>{0}</p>", txtBxLanguesParlees.Text);

            // =============================
            // HISTOIRE
            // =============================
            sb.AppendLine("<h2>Histoire</h2>");
            sb.AppendFormat("<p>{0}</p>", rtbHistoire.Text);

            // =============================
            // DESCRIPTION PHYSIQUE
            // =============================
            sb.AppendLine("<h2>Description physique</h2>");
            sb.AppendFormat("<p>{0}</p>", rchTxtBxDescriptionPhysique.Text);

            // =============================
            // OBJECTIFS
            // =============================
            sb.AppendLine("<h2>Objectifs</h2>");
            sb.AppendFormat("<p>Objectif mineur : {0}</p>", txtBxObjctfMineur.Text);
            sb.AppendFormat("<p>Objectif moyen : {0}</p>", txtBxObjctfMoyen.Text);
            sb.AppendFormat("<p>Objectif majeur : {0}</p>", txtBxObjctfMajeur.Text);

            // =============================
            // PERSONNALITÉ
            // =============================
            sb.AppendLine("<h2>Personnalité</h2>");
            sb.AppendLine("<h3>Traits de personnalité :</h3>");
            sb.AppendFormat("<p>{0}</p>", txtBxTraitPersonnalite.Text);

            sb.AppendLine("<h3>Désir caché :</h3>");
            sb.AppendFormat("<p>{0}</p>", txtBxDesirsCaches.Text);

            // =============================
            // FIN ONGLET INFOS
            // =============================
            sb.AppendLine(@"
            </div>
            ");

            return sb.ToString();
        }
        private string BuildCaracteristiquesHtml()
        {
            var sb = new StringBuilder();

            sb.AppendLine("<div class='tab' data-group='custom' data-tab='caracteristiques'>");

            // =============================
            // CARACTÉRISTIQUES
            // =============================
            sb.AppendLine("<h2>Caractéristiques</h2>");
            sb.AppendLine(@"
            <table>
                <thead>
                    <tr>
                        <th style='text-align:center;'>Corps</th>
                        <th style='text-align:center;'>Esprit</th>
                        <th style='text-align:center;'>Relationnel</th>
                    </tr>
                </thead>
                <tbody>
                    <tr>
                        <td style='text-align:center;'>" + numUpDwnPtsCorps.Value + @"</td>
                        <td style='text-align:center;'>" + numUpDwnPtsEsprit.Value + @"</td>
                        <td style='text-align:center;'>" + numUpDwnPtsRelationnel.Value + @"</td>
                    </tr>
                </tbody>
            </table>
            ");

            // =============================
            // COMPÉTENCES DE COMBAT
            // =============================
            sb.AppendLine("<h2>Compétences de combat</h2>");
            sb.AppendLine(@"
            <table>
                <thead>
                    <tr>
                        <th style='text-align:center;'>Nom</th>
                        <th style='text-align:center;'>Score</th>
                    </tr>
                </thead>
                <tbody>
                    <tr><td style='text-align:center;'>Dextérité</td><td style='text-align:center;'>" + numUpDwnDexterite.Value + @"</td></tr>
                    <tr><td style='text-align:center;'>Initiative</td><td style='text-align:center;'>" + numUpDwnInitiative.Value + @"</td></tr>
                    <tr><td style='text-align:center;'>Déplacement</td><td style='text-align:center;'>" + numUpDwnDeplacement.Value + @"</td></tr>
                </tbody>
            </table>
            ");

            // =============================
            // COMPÉTENCES DE CORPS
            // =============================
            sb.AppendLine("<h2>Compétences de corps</h2>");
            sb.AppendLine(@"
            <table>
                <thead>
                    <tr><th style='text-align:center;'>Nom</th style='text-align:center;'><th>Score</th></tr>
                </thead>
                <tbody>
                    <tr><td style='text-align:center;'>Agilité</td><td style='text-align:center;'>" + numUpDwnAgilite.Value + @"</td></tr>
                    <tr><td style='text-align:center;'>Course</td><td style='text-align:center;'>" + numUpDwnCourse.Value + @"</td></tr>
                    <tr><td style='text-align:center;'>Discrétion</td><td style='text-align:center;'>" + numUpDwnDiscretion.Value + @"</td></tr>
                    <tr><td style='text-align:center;'>Équilibre</td><td style='text-align:center;'>" + numUpDwnEquilibre.Value + @"</td></tr>
                    <tr><td style='text-align:center;'>Escalade</td><td style='text-align:center;'>" + numUpDwnEscalade.Value + @"</td></tr>
                    <tr><td style='text-align:center;'>Force</td><td style='text-align:center;'>" + numUpDwnForce.Value + @"</td></tr>
                    <tr><td style='text-align:center;'>Fouilles</td><td style='text-align:center;'>" + numUpDwnFouilles.Value + @"</td></tr>
                    <tr><td style='text-align:center;'>Lancer</td><td style='text-align:center;'>" + numUpDwnLancer.Value + @"</td></tr>
                    <tr><td style='text-align:center;'>Lutte</td><td style='text-align:center;'>" + numUpDwnLutte.Value + @"</td></tr>
                    <tr><td style='text-align:center;'>Natation</td><td style='text-align:center;'>" + numUpDwnNatation.Value + @"</td></tr>
                    <tr><td style='text-align:center;'>Vigueur</td><td style='text-align:center;'>" + numUpDwnVigueur.Value + @"</td></tr>
                </tbody>
            </table>
            ");

            // =============================
            // COMPÉTENCES D’ESPRIT
            // =============================
            sb.AppendLine("<h2>Compétences d’esprit</h2>");
            sb.AppendLine(@"
            <table>
                <thead>
                    <tr><th style='text-align:center;'>Nom</th><th style='text-align:center;'>Score</th></tr>
                </thead>
                <tbody>
                    <tr><td style='text-align:center;'>Concentration</td><td style='text-align:center;'>" + numUpDwnConcentration.Value + @"</td></tr>
                    <tr><td style='text-align:center;'>Essence</td><td style='text-align:center;'>" + numUpDwnEssence.Value + @"</td></tr>
                    <tr><td style='text-align:center;'>Logique</td><td style='text-align:center;'>" + numUpDwnLogique.Value + @"</td></tr>
                    <tr><td style='text-align:center;'>Mémoire</td><td style='text-align:center;'>" + numUpDwnMemoire.Value + @"</td></tr>
                    <tr><td style='text-align:center;'>Orientation</td><td style='text-align:center;'>" + numUpDwnOrientation.Value + @"</td></tr>
                    <tr><td style='text-align:center;'>Perception</td><td style='text-align:center;'>" + numUpDwnPerception.Value + @"</td></tr>
                    <tr><td style='text-align:center;'>Volonté</td><td style='text-align:center;'>" + numUpDwnVolonte.Value + @"</td></tr>
                </tbody>
            </table>
            ");

            // =============================
            // COMPÉTENCES DE RELATIONNEL
            // =============================
            sb.AppendLine("<h2>Compétences de relationnel</h2>");
            sb.AppendLine(@"
            <table>
                <thead>
                    <tr><th style='text-align:center;'>Nom</th><th style='text-align:center;'>Score</th></tr>
                </thead>
                <tbody>
                    <tr><td style='text-align:center;'>Apaisement</td><td style='text-align:center;'>" + numUpDwnApaisement.Value + @"</td></tr>
                    <tr><td style='text-align:center;'>Charme</td><td style='text-align:center;'>" + numUpDwnCharme.Value + @"</td></tr>
                    <tr><td style='text-align:center;'>Comédie</td><td style='text-align:center;'>" + numUpDwnComedie.Value + @"</td></tr>
                    <tr><td style='text-align:center;'>Commandement</td><td style='text-align:center;'>" + numUpDwnCommandement.Value + @"</td></tr>
                    <tr><td style='text-align:center;'>Intimidation</td><td style='text-align:center;'>" + numUpDwnIntimidation.Value + @"</td></tr>
                    <tr><td style='text-align:center;'>Perspicacité</td><td style='text-align:center;'>" + numUpDwnPerspicacite.Value + @"</td></tr>
                    <tr><td style='text-align:center;'>Provocation</td><td style='text-align:center;'>" + numUpDwnProvocation.Value + @"</td></tr>
                    <tr><td style='text-align:center;'>Tromperie</td><td style='text-align:center;'>" + numUpDwnTromperie.Value + @"</td></tr>
                </tbody>
            </table>
            ");

            // =============================
            // SPÉCIALITÉS
            // =============================
            sb.AppendLine("<h2>Spécialités</h2>");
            sb.AppendLine(@"
            <table>
                <thead>
                    <tr>
                        <th style='text-align:center;'>Nom</th>
                        <th style='text-align:center;'>Score</th>
                    </tr>
                </thead>
                <tbody>
            ");

            foreach (TabPage page in tbCtrlSpecialites.TabPages)
            {
                FlowLayoutPanel flp = page.Controls
                                          .OfType<FlowLayoutPanel>()
                                          .FirstOrDefault();

                if (flp == null) continue;

                foreach (Control ctrl in flp.Controls)
                {
                    TableLayoutPanel container = ctrl as TableLayoutPanel;
                    if (container == null) continue;

                    NumericUpDown nud = container.Controls
                                                  .OfType<NumericUpDown>()
                                                  .FirstOrDefault();

                    if (nud == null) continue;
                    if (nud.Value <= 0) continue;

                    string nom = nud.Tag?.ToString();
                    string score = nud.Value.ToString();

                    sb.AppendLine("<tr>");
                    sb.AppendFormat("<td style='text-align:center;'>{0}</td>", nom);
                    sb.AppendFormat("<td style='text-align:center;'>{0}</td>", score);
                    sb.AppendLine("</tr>");
                }
            }

            sb.AppendLine("</tbody></table>");

            sb.AppendLine(" </div>"); // fin tab caracteristiques
            return sb.ToString();
        }
        private string BuildSortsHtml()
        {
            Dictionary<string, string> sortsOrAptitudes = new Dictionary<string, string>();

            var sb = new StringBuilder();

            // =============================
            // JEUX DE SORTS ET APTITUDES
            // =============================
            sb.AppendLine("<h2>Jeux de sorts et aptitudes</h2>");
            sb.AppendLine(@"
            <table>
                <thead>
                    <tr>
                        <th style='text-align:center;'>Nom</th>
                        <th style='text-align:center;'>Score</th>
                    </tr>
                </thead>
                <tbody>
            ");

            foreach (var item in lstBxChoixSortsAptitudes.Items)
            {
                string raw = item.ToString();

                // Sécurité minimale
                if (!raw.Contains(";")) continue;

                string[] parts = raw.Split(';');
                if (parts.Length != 2) continue;

                string nom = parts[0].Trim();
                string score = parts[1].Trim();

                // Optionnel : ignorer score 0
                if (score == "0") continue;

                sb.AppendLine("<tr>");
                sb.AppendFormat("<td style='text-align:center;'>{0}</td>", nom);
                sb.AppendFormat("<td style='text-align:center;'>{0}</td>", score);
                sb.AppendLine("</tr>");
            }

            sb.AppendLine("</tbody></table>");

            // =============================
            // SORTS / APTITUDES
            // =============================
            sb.AppendLine("<h2>Sorts / Aptitudes</h2>");

            foreach (Control ctrl in flpSortsAptitudesPersonnages.Controls)
            {
                Label lbl = ctrl as Label;
                if (lbl == null) continue;

                string nom = lbl.Text;

                // 1️⃣ Tentative aptitude
                Dictionary<string, string> data =
                    Controller.NewAptitudesController.GetAptitudeInformationsByName(nom);

                bool isAptitude = !string.IsNullOrWhiteSpace(data["Domaine"]);

                if (!isAptitude)
                {
                    // =============================
                    // SORT
                    // =============================
                    data = Controller.SortsController.GetSortInformationsByName(nom);

                    sb.AppendLine(@"
                                <table border='1' width='100%' cellpadding='6'>
                                    <tbody>
                    ");
                    sb.AppendFormat("<tr><th colspan='2'>{0}</th></tr>", data["Nom"]);
                    sb.AppendFormat("<tr><td style='text-align:center;'><strong>Domaine :</strong></td><td style='text-align:center;'>{0}</td></tr>", data["Domaine"]);
                    sb.AppendFormat("<tr><td style='text-align:center;'><strong>Type :</strong></td><td style='text-align:center;'>{0}</td></tr>", data["Type"]);
                    sb.AppendFormat(
                      "<tr><td style='text-align:center;'><strong>Portée :</strong></td><td style='text-align:center;'>{0}</td></tr>",
                      data["Portee"]?.ToString() ?? "-"
                    );

                    sb.AppendFormat("<tr><td style='text-align:center;'><strong>Durée :</strong></td><td style='text-align:center;'>{0}</td></tr>", data["Duree"]);
                    sb.AppendFormat("<tr><td style='text-align:center;'><strong>Limites :</strong></td><td style='text-align:center;'>{0}</td></tr>", data["Limites"]);
                    sb.AppendFormat("<tr><td style='text-align:center;'><strong>Sauvegarde :</strong></td><td style='text-align:center;'>{0}</td></tr>", data["Sauvegarde"]);
                    sb.AppendFormat("<tr><td style='text-align:center;'><strong>Incantations :</strong></td><td style='text-align:center;'>{0}</td></tr>", data["Incantations"]);
                    sb.AppendFormat("<tr><td style='text-align:center;'><strong>Composantes :</strong></td><td style='text-align:center;'>{0}</td></tr>", data["Composantes"]);
                    sb.AppendFormat("<tr><td style='text-align:center;'><strong>Ingrédients :</strong></td><td style='text-align:center;'>{0}</td></tr>", data["Ingredients"]);
                    sb.AppendFormat("<tr><td style='text-align:center;'><strong>Intentions :</strong></td><td style='text-align:center;'>{0}</td></tr>", data["Intentions"]);
                    sb.AppendFormat(@"
                                <tr>
                                    <td colspan='2'><strong>Effet(s) :</strong><br>{0}</td>
                                </tr>", data["Effets"]);

                    sb.AppendLine("</tbody></table>");
                }
                else
                {
                    // =============================
                    // APTITUDE
                    // =============================
                    sb.AppendLine(@"
                                <table border='1' width='100%' cellpadding='6'>
                                    <tbody>
                                ");
                    sb.AppendFormat("<tr><th colspan='2'>{0}</th></tr>", data["Nom"]);
                    sb.AppendFormat("<tr><td style='text-align:center;'><strong>Domaine :</strong></td><td style='text-align:center;'>{0}</td></tr>", data["Domaine"]);
                    sb.AppendFormat("<tr><td style='text-align:center;'><strong>Type :</strong></td><td style='text-align:center;'>{0}</td></tr>", data["Type"]);
                    sb.AppendFormat(
                      "<tr><td style='text-align:center;'><strong>Portée :</strong></td><td style='text-align:center;'>{0}</td></tr>",
                      data["Portee"]?.ToString() ?? "-"
                    );
                    sb.AppendFormat("<tr><td style='text-align:center;'><strong>Durée :</strong></td><td style='text-align:center;'>{0}</td></tr>", data["Duree"]);
                    sb.AppendFormat("<tr><td style='text-align:center;'><strong>Limites :</strong></td><td style='text-align:center;'>{0}</td></tr>", data["Limites"]);
                    sb.AppendFormat("<tr><td style='text-align:center;'><strong>Sauvegarde :</strong></td><td style='text-align:center;'>{0}</td></tr>", data["Sauvegarde"]);
                    sb.AppendFormat(@"
                                    <tr>
                                        <td colspan='2'><strong>Effet(s) :</strong><br>{0}</td>
                                    </tr>", data["Effets"]);

                    sb.AppendLine("</tbody></table>");
                }
            }

            sb.AppendLine("</div>"); // fin tab sorts
            return sb.ToString();
        }
        private string BuildEquipementsHtml()
        {
            var sb = new StringBuilder();

            // =============================
            // ARMES
            // =============================
            sb.AppendLine("<h2>Armes</h2>");

            foreach (var item in chkLBxArmesInventaire.Items)
            {
                string raw = item.ToString();
                if (!raw.Contains(";")) continue;

                string[] parts = raw.Split(';');
                string nom = parts[0];
                string quantite = parts[1];
                var arme = Controller.ArmesController.GetArmeInformationsByName(nom);

                sb.AppendLine(@"
                                <table border='1' width='100%' cellpadding='6'>
                <tbody>");
                sb.AppendFormat("<tr><th colspan='2'>{0}</th></tr>", arme["Nom"]);
                sb.AppendFormat("<tr><td style='text-align:center;'><strong>Type :</strong></td><td style='text-align:center;'>{0}</td></tr>", arme["Type"]);
                sb.AppendFormat("<tr><td style='text-align:center;'><strong>Prérequis :</strong></td><td style='text-align:center;'>{0}</td></tr>", arme["Prerequis"]);
                sb.AppendFormat("<tr><td style='text-align:center;'><strong>Mains :</strong></td><td style='text-align:center;'>{0}</td></tr>", arme["Mains"]);
                sb.AppendFormat("<tr><td style='text-align:center;'><strong>Portée :</strong></td><td style='text-align:center;'>{0}</td></tr>", arme["Portee"]);
                sb.AppendFormat("<tr><td style='text-align:center;'><strong>Poids :</strong></td><td style='text-align:center;'>{0}</td></tr>", arme["Poids"]);
                sb.AppendFormat("<tr><td style='text-align:center;'><strong>Dégâts :</strong></td><td style='text-align:center;'>{0}</td></tr>", arme["Degats"]);
                sb.AppendFormat("<tr><td style='text-align:center;'><strong>Jet :</strong></td><td style='text-align:center;'>{0}</td></tr>", arme["Jet"]);
                sb.AppendFormat("<tr><td style='text-align:center;'><strong>Valeur :</strong></td><td style='text-align:center;'>{0}</td></tr>", arme["Valeur"]);
                sb.AppendFormat("<tr><td colspan='2'><strong>Effet(s) :</strong> {0}</td></tr>", arme["Effet"]);
                sb.AppendFormat("<tr><td colspan='2'><strong>Quantité :</strong> {0}</td></tr>", quantite);
                sb.AppendLine("</tbody></table>");
            }

            // =============================
            // ARMURES
            // =============================
            sb.AppendLine("<h2>Armures</h2>");

            foreach (var item in chkLBxArmuresInventaire.Items)
            {
                string raw = item.ToString();
                if (!raw.Contains(";")) continue;

                string[] parts = raw.Split(';');
                string nom = parts[0];
                string quantite = parts[1];

                var armure = Controller.ArmuresController.GetArmureInformationsByName(nom);

                sb.AppendLine(@"
                                <table border='1' width='100%' cellpadding='6'>
                <tbody>");
                sb.AppendFormat("<tr><th colspan='2'>{0}</th></tr>", armure["Nom"]);
                sb.AppendFormat("<tr><td style='text-align:center;'><strong>Taille :</strong></td><td style='text-align:center;'>{0}</td></tr>", armure["Taille"]);
                sb.AppendFormat("<tr><td style='text-align:center;'><strong>Type :</strong></td><td style='text-align:center;'>{0}</td></tr>", armure["Type"]);
                sb.AppendFormat("<tr><td style='text-align:center;'><strong>Prérequis :</strong></td><td style='text-align:center;'>{0}</td></tr>", armure["Prerequis"]);
                sb.AppendFormat("<tr><td style='text-align:center;'><strong>Défense :</strong></td><td style='text-align:center;'>{0}</td></tr>", armure["Defense"]);

                sb.AppendLine("<tr><th colspan='2'>Résistances</th></tr>");
                sb.AppendFormat("<tr><td style='text-align:center;'>Tranchant :</td><td style='text-align:center;'>{0}</td></tr>", armure["Tranchant"]);
                sb.AppendFormat("<tr><td style='text-align:center;'>Contondant :</td><td style='text-align:center;'>{0}</td></tr>", armure["Contondant"]);
                sb.AppendFormat("<tr><td style='text-align:center;'>Perforant :</td><td style='text-align:center;'>{0}</td></tr>", armure["Perforant"]);
                sb.AppendFormat("<tr><td style='text-align:center;'>Ignée :</td><td style='text-align:center;'>{0}</td></tr>", armure["Ignee"]);
                sb.AppendFormat("<tr><td style='text-align:center;'>Aquatique :</td><td style='text-align:center;'>{0}</td></tr>", armure["Aquatique"]);
                sb.AppendFormat("<tr><td style='text-align:center;'>Céleste :</td><td style='text-align:center;'>{0}</td></tr>", armure["Celeste"]);
                sb.AppendFormat("<tr><td style='text-align:center;'>Terrestre :</td><td style='text-align:center;'>{0}</td></tr>", armure["Terrestre"]);
                sb.AppendFormat("<tr><td style='text-align:center;'>Choc :</td><td style='text-align:center;'>{0}</td></tr>", armure["Choc"]);
                sb.AppendFormat("<tr><td style='text-align:center;'>Acide :</td><td style='text-align:center;'>{0}</td></tr>", armure["Acide"]);
                sb.AppendFormat("<tr><td style='text-align:center;'>Pression :</td><td style='text-align:center;'>{0}</td></tr>", armure["Pression"]);

                sb.AppendLine("<tr><th colspan='2'>Caractéristiques</th></tr>");
                sb.AppendFormat("<tr><td style='text-align:center;'><strong>Poids :</strong></td><td style='text-align:center;'>{0}</td></tr>", armure["Poids"]);
                sb.AppendFormat("<tr><td style='text-align:center;'><strong>Valeur :</strong></td><td style='text-align:center;'>{0}</td></tr>", armure["Valeur"]);
                sb.AppendFormat("<tr><td style='text-align:center;'><strong>Froid :</strong></td><td style='text-align:center;'>{0}</td></tr>", armure["Froid"]);
                sb.AppendFormat("<tr><td style='text-align:center;'><strong>Chaleur :</strong></td><td style='text-align:center;'>{0}</td></tr>", armure["Chaleur"]);
                sb.AppendFormat("<tr><td style='text-align:center;'><strong>Composition :</strong></td><td style='text-align:center;'>{0}</td></tr>", armure["Composition"]);

                sb.AppendFormat("<tr><td colspan='2'><strong>Effet(s) :</strong> {0}</td></tr>", armure["Effets"]);
                sb.AppendFormat("<tr><td colspan='2'><strong>Quantité :</strong> {0}</td></tr>", quantite);
                sb.AppendLine("</tbody></table>");
            }

            // =============================
            // OBJETS
            // =============================
            sb.AppendLine("<h2>Objets et consommables</h2>");

            foreach (var item in chkLBxObjetsInventaire.Items)
            {
                string raw = item.ToString();
                if (!raw.Contains(";")) continue;

                string[] parts = raw.Split(';');
                string nom = parts[0];
                string quantite = parts[1];

                var objet = Controller.ObjetsController.GetObjetInformationsByName(nom);

                sb.AppendLine(@"
                                <table border='1' width='100%' cellpadding='6'>
                 <tbody>");
                sb.AppendFormat("<tr><th colspan='2'>{0}</th></tr>", objet["Nom"]);
                sb.AppendFormat("<tr><td style='text-align:center;'><strong>Type :</strong></td><td style='text-align:center;'>{0}</td></tr>", objet["Type"]);
                sb.AppendFormat("<tr><td style='text-align:center;'><strong>Consommable :</strong></td><td style='text-align:center;'>{0}</td></tr>", objet["Consommable"]);
                sb.AppendFormat("<tr><td style='text-align:center;'><strong>Poids :</strong></td><td style='text-align:center;'>{0}</td></tr>", objet["Poids"]);
                sb.AppendFormat("<tr><td style='text-align:center;'><strong>Valeur :</strong></td><td style='text-align:center;'>{0}</td></tr>", objet["Valeur"]);
                sb.AppendFormat("<tr><td style='text-align:center;' colspan='2'><strong>Effet(s) :</strong> {0}</td></tr>", objet["Effet"]);
                sb.AppendFormat("<tr><td style='text-align:center;' colspan='2'><strong>Quantité :</strong> {0}</td></tr>", quantite);
                sb.AppendLine("</tbody></table>");
            }

            sb.AppendLine("</div>");
            return sb.ToString();
        }
        private void ExportHtmlToFile(string html)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Fichier HTML (*.html)|*.html";
                sfd.Title = "Exporter la fiche personnage";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    File.WriteAllText(sfd.FileName, html, Encoding.UTF8);
                }
            }
        }

        #endregion
    }
}
