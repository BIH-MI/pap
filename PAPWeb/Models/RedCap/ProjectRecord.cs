// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
// 
//     http://www.apache.org/licenses/LICENSE-2.0
// 
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.

namespace PAP.Web.Models.RedCap
{
    public class ProjectRecord
    {
        public required string record_id { get; set; }
        public string start_ts { get; set; }
        public string survey_select { get; set; }
        public string select_project { get; set; }
        public string startseite_complete { get; set; }
        public string redirect_bestehendes_projekt_complete { get; set; }

        public required string title { get; set; } // max 255 Zeichen
        public required string akronym { get; set; } // nur Kleinbuchstaben und Zahlen, max 20 Zeichen
        public required string short_desc { get; set; } // max 255 Zeichen
        public string desc { get; set; }
        public string doc_upload { get; set; } // Begleitdokumente  (optional) zur Beschreibung des Projekts
        public string doc_upload2 { get; set; }
        public string doc_upload3 { get; set; }

        public string begin_date { get; set; }
        public string end_date { get; set; }

        public required string contact_pi_email { get; set; }
        public string contact_pi { get; set; }
        public string contact_pi_ad { get; set; }
        public string contact_pi_ad_dn { get; set; }
        public string org { get; set; } = "999";
        public required string org_other { get; set; }

        public required string contact_email { get; set; }
        public string contact { get; set; }
        public string contact_ad { get; set; }
        public string contact_ad_dn { get; set; }
        public string contact2_email { get; set; }
        public string contact2 { get; set; }
        public string contact2_ad { get; set; }
        public string contact2_ad_dn { get; set; }
        public string contact3_email { get; set; }
        public string contact3 { get; set; }
        public string contact3_ad { get; set; }
        public string contact3_ad_dn { get; set; }
        public string contact4_email { get; set; }
        public string contact4 { get; set; }
        public string contact4_ad { get; set; }
        public string contact4_ad_dn { get; set; }
        public string contact5_email { get; set; }
        public string contact5 { get; set; }
        public string contact5_ad { get; set; }
        public string contact5_ad_dn { get; set; }

        // Legal basis checkboxes
        public string legal_basis___research { get; set; }
        public string legal_basis___care { get; set; }
        public string legal_basis___qa { get; set; }
        public string legal_basis___infection_protection { get; set; }
        public string legal_basis___other { get; set; } = "1";
        public required string legal_basis_other { get; set; }
        public string legal_basis_research { get; set; }

        public string ethics_clearance { get; set; } // yes, Bereits genehmigt | unknown, In Prüfung | no, Nicht benötigt
        public string ethics_clearance_no { get; set; }
        public string ethics_clearance_upload { get; set; } // Ethikantrag hochladen
        public string ethics_clearance_upload2 { get; set; } // Ethikvotum hochladen
        public string ethics_clearance_no_need { get; set; } // wenn no

        public string privacy_clearance { get; set; } // yes, Positive Abstimmung mit CTO/Datenschutzvotum/DSFA | unconfirmed, Noch in Abstimmung | no, Nicht zutreffend | unknown, Unbekannt
        public string privacy_clearance_cto_code { get; set; } // wenn yes, unconfirmed or unknown
        public string privacy_clearance_no_need { get; set; } // wenn no

        public string pseudo_type { get; set; } // 0, keine. Ausleitung als Klardaten | 1, Pseudonyme sind bereits Projekt-seitig definiert | 2, Pseudonyme sollen durch die Health Data Services erstellt 
        public string pseudo_no_need { get; set; } // wenn 0

        // Financing checkboxes
        public string financing___third_party_funding { get; set; }
        public string financing___clinical_funding { get; set; }
        public string financing___other { get; set; } = "1";
        public string financing___na { get; set; }
        public required string financing_other { get; set; }

        // Scope checkboxes
        public string scope___local { get; set; }
        public string scope___regional { get; set; }
        public string scope___national { get; set; }
        public string scope___european { get; set; }
        public string scope___international { get; set; }
        public string scope___other { get; set; } = "1";
        public required string scope_other { get; set; }

        // HDP involvement
        public string hdp_involvement___data_provision { get; set; }
        public string hdp_involvement___implementation { get; set; }
        public string hdp_involvement___infrastructure { get; set; }
        public string hdp_involvement___service { get; set; }
        public string hdp_involvement___other { get; set; }
        public string hdp_involvement_other { get; set; }

        // Type checkboxes
        public string type___audit { get; set; }
        public string type___qm { get; set; }
        public string type___cdss { get; set; }
        public string type___research_project { get; set; }
        public string type___funding_programme { get; set; }
        public string type___infrastructure { get; set; }
        public string type___patient_recruitment { get; set; }
        public string type___poc { get; set; }
        public string type___service { get; set; }
        public string type___study { get; set; }
        public string type___collaborative_research { get; set; }
        public string type___care_research { get; set; }
        public string type___other { get; set; } = "1";
        public required string type_other { get; set; }

        // Data categories checkboxes
        public string data_categories___1 { get; set; }
        public string data_categories___2 { get; set; }
        public string data_categories___3 { get; set; }
        public string data_categories___4 { get; set; }
        public string data_categories___5 { get; set; }
        public string data_categories___6 { get; set; }
        public string data_categories___7 { get; set; }
        public string data_categories___8 { get; set; }
        public string data_categories___9 { get; set; }
        public string data_categories___10 { get; set; }
        public string data_categories___11 { get; set; }
        public string data_categories___12 { get; set; }
        public string data_categories___13 { get; set; }
        public string data_categories___14 { get; set; }
        public string data_categories___15 { get; set; }
        public string data_categories___16 { get; set; }
        public string data_categories___17 { get; set; }
        public string data_categories___18 { get; set; }
        public string data_categories___999 { get; set; } = "1";
        public required string data_categories_other { get; set; }

        public string hpc_needed { get; set; } // 0, Nein | 1, Ja

        // HPC resources
        public string hpc_ressources___2 { get; set; }
        public string hpc_ressources___3 { get; set; }
        public string hpc_ressources___4 { get; set; }
        public string hpc_ressources___999 { get; set; }
        public string hpc_ressources_other { get; set; }

        // Completion fields
        public string neues_projekt_complete { get; set; } = "2"; // 0 = uncomplete, 1 = Unverified, 2 = Complete
        public string redirect_neues_projekt_complete { get; set; }

        // Workflow fields
        public string wf_akronym { get; set; }
        public string wf_wiki_id { get; set; }
        public string wf_project_status { get; set; }
        public string wf_project_notes { get; set; }
        public string wf_wiki_sync_yn { get; set; }
        public string wf_wiki_sync_log { get; set; }
        public string wf_gitlab_sync_yn { get; set; }
        public string wf_gitlab_sync_done_yn { get; set; }
        public string wf_gitlab_sync_log { get; set; }
        public string wf_gitlab_sync_link { get; set; }
        public string wf_gitlab_issue_tpl { get; set; }
        public string wf_hdl_onboarding_yn { get; set; }
        public string wf_hdl_onboarding_log { get; set; }
        public string wf_hdl_onboarding_link { get; set; }
        public string wf_hdl_onboarding_usr_link { get; set; }
        public string wf_hdl_onboarding_tpl { get; set; }
        public string wf_hdl_onboarding_usr_tpl { get; set; }
        public string workflow_complete { get; set; }
    }
}