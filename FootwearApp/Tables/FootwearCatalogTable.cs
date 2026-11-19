namespace FootwearApp.Tables
{
    public class FootwearCatalogTable
    {
        
        public int article { get; set; }
        public string name { get; set; } = "";
        public int id_shoe_type { get; set; }
        public int id_audience { get; set; }
        public int id_brand { get; set; }
        public int id_upper_material { get; set; }
        public int id_lining_material { get; set; }
        public int id_sole_material { get; set; }
        public string color { get; set; } = "";
        public string sizes { get; set; } = "";
        public string season { get; set; } = "";
        public int price { get; set; }
        public int id_category { get; set; }
        public int id_country { get; set; }
        public int id_sole_type { get; set; }
        public string shaft_height { get; set; } = "";
        public string width_fit { get; set; } = "";
        public string fastener { get; set; } = "";
        public int has_membrane { get; set; }
        public int id_style { get; set; }
        public string collection { get; set; } = "";
        public int warranty_months { get; set; }

        
        public string shoe_type_name { get; set; } = "";
        public string audience_name { get; set; } = "";
        public string brand_name { get; set; } = "";
        public string upper_material_name { get; set; } = "";
        public string lining_material_name { get; set; } = "";
        public string sole_material_name { get; set; } = "";
        public string category_name { get; set; } = "";
        public string country_name { get; set; } = "";
        public string sole_name { get; set; } = "";
        public string style_name { get; set; } = "";
        public string membrane { get; set; } = "";

        public FootwearCatalogTable() { }
    }
}