namespace BookingRapidAPI.Models
{
    public class BookingHotelDetailViewModel
    {
        public class Rootobject
        {
            public int hotel_id { get; set; }
            public string hotel_name { get; set; }
            public string hotel_name_trans { get; set; }
            public string wl_dest_id { get; set; }
            public int accommodation_type { get; set; }
            public string url { get; set; }
            public string accommodation_type_name { get; set; }
            public string hotel_address_line { get; set; }
            public string country_trans { get; set; }
            public string countrycode { get; set; }
            public string district { get; set; }
            public string zip { get; set; }
            public string city { get; set; }
            public string city_name_en { get; set; }
            public string city_trans { get; set; }
            public string city_in_trans { get; set; }
            public int district_id { get; set; }
            public string address { get; set; }
            public string address_trans { get; set; }
            public string timezone { get; set; }
            public int ufi { get; set; }
            public int seen_cc_app_rp_missing_fac { get; set; }
            public string default_language { get; set; }
            public string rare_find_state { get; set; }
            public float latitude { get; set; }
            public float longitude { get; set; }
            public string generated_property_title { get; set; }
            public string currency_code { get; set; }
            public string cvc_required { get; set; }
            public string default_wishlist_name { get; set; }
            public int is_in_real_heart { get; set; }
            public int is_vp2_enrolled { get; set; }
            public int is_crimea { get; set; }
            public int is_city_center { get; set; }
            public object is_exclusive { get; set; }
            public int is_preferred_plus { get; set; }
            public int is_hotel_ctrip { get; set; }
            public int is_closed { get; set; }
            public int is_cash_accepted_check_enabled { get; set; }
            public int is_cpv2_property { get; set; }
            public int is_preferred { get; set; }
            public int is_family_friendly { get; set; }
            public int hotel_include_breakfast { get; set; }
            public int soldout { get; set; }
            public int cant_book { get; set; }
            public string cc_required { get; set; }
            public object opted_out_from_gallery_changes { get; set; }
            public int address_required { get; set; }
            public int qualifies_for_no_cc_reservation { get; set; }
            public int max_rooms_in_reservation { get; set; }
            public int is_tpi_exclusive_property { get; set; }
            public string average_room_size_for_ufi_m2 { get; set; }
            public int seen_cc_app_hp_missing_info { get; set; }
            public string cc1 { get; set; }
            public int review_nr { get; set; }
            public string payment_product { get; set; }
            public object genius_rates_can_be_available { get; set; }
            public float distance_to_cc { get; set; }
            public Wifi_Review_Score wifi_review_score { get; set; }
            public int class_is_estimated { get; set; }
            public Booking_Home booking_home { get; set; }
            public Languages_Spoken languages_spoken { get; set; }
            public string[] spoken_languages { get; set; }
            public string hotel_facilities { get; set; }
            public Breakfast_Review_Score breakfast_review_score { get; set; }
            public Facilities_Block facilities_block { get; set; }
            public object[] tax_exceptions { get; set; }
            public Property_Policy_Display_Details property_policy_display_details { get; set; }
            public Payment_Detail payment_detail { get; set; }
            public Property_Highlight_Strip[] property_highlight_strip { get; set; }
            public Aggregated_Data aggregated_data { get; set; }
            public int[] districts { get; set; }
            public string[] family_facilities { get; set; }
            public Hotel_Text hotel_text { get; set; }
            public Top_Ufi_Benefits[] top_ufi_benefits { get; set; }
            public Preference[] preferences { get; set; }
            public Block[] block { get; set; }
            public Composite_Price_Breakdown composite_price_breakdown { get; set; }
        }

        public class Wifi_Review_Score
        {
            public float rating { get; set; }
        }

        public class Booking_Home
        {
        }

        public class Languages_Spoken
        {
            public string[] languagecode { get; set; }
        }

        public class Breakfast_Review_Score
        {
            public int review_score { get; set; }
            public string review_score_word { get; set; }
            public string review_snippet { get; set; }
            public int review_number { get; set; }
            public int review_count { get; set; }
            public int rating { get; set; }
        }

        public class Facilities_Block
        {
            public string type { get; set; }
            public string name { get; set; }
            public Facility[] facilities { get; set; }
        }

        public class Facility
        {
            public string icon { get; set; }
            public string name { get; set; }
        }

        public class Property_Policy_Display_Details
        {
            public object legal_cases { get; set; }
        }

        public class Payment_Detail
        {
            public string model { get; set; }
        }

        public class Aggregated_Data
        {
            public int has_kitchen { get; set; }
            public int has_refundable { get; set; }
            public Common_Kitchen_Fac[] common_kitchen_fac { get; set; }
            public int has_seating { get; set; }
            public int has_nonrefundable { get; set; }
        }

        public class Common_Kitchen_Fac
        {
            public string name { get; set; }
            public int id { get; set; }
        }

        public class Hotel_Text
        {
        }

        public class Composite_Price_Breakdown
        {
            public Price_Display_Config[] price_display_config { get; set; }
            public Net_Amount net_amount { get; set; }
            public int has_long_stays_monthly_rate_price { get; set; }
            public Excluded_Amount excluded_amount { get; set; }
            public Gross_Amount_Hotel_Currency gross_amount_hotel_currency { get; set; }
            public Item[] items { get; set; }
            public int has_long_stays_weekly_rate_price { get; set; }
            public Gross_Amount gross_amount { get; set; }
            public Gross_Amount_Per_Night gross_amount_per_night { get; set; }
            public object[] benefits { get; set; }
            public All_Inclusive_Amount_Hotel_Currency all_inclusive_amount_hotel_currency { get; set; }
            public Included_Taxes_And_Charges_Amount included_taxes_and_charges_amount { get; set; }
            public All_Inclusive_Amount all_inclusive_amount { get; set; }
            public Charges_Details charges_details { get; set; }
        }

        public class Net_Amount
        {
            public string amount_unrounded { get; set; }
            public float value { get; set; }
            public string amount_rounded { get; set; }
            public string currency { get; set; }
        }

        public class Excluded_Amount
        {
            public string currency { get; set; }
            public string amount_rounded { get; set; }
            public int value { get; set; }
            public string amount_unrounded { get; set; }
        }

        public class Gross_Amount_Hotel_Currency
        {
            public float value { get; set; }
            public string amount_unrounded { get; set; }
            public string currency { get; set; }
            public string amount_rounded { get; set; }
        }

        public class Gross_Amount
        {
            public string amount_rounded { get; set; }
            public string currency { get; set; }
            public string amount_unrounded { get; set; }
            public float value { get; set; }
        }

        public class Gross_Amount_Per_Night
        {
            public string amount_unrounded { get; set; }
            public float value { get; set; }
            public string amount_rounded { get; set; }
            public string currency { get; set; }
        }

        public class All_Inclusive_Amount_Hotel_Currency
        {
            public string amount_rounded { get; set; }
            public string currency { get; set; }
            public string amount_unrounded { get; set; }
            public float value { get; set; }
        }

        public class Included_Taxes_And_Charges_Amount
        {
            public string amount_unrounded { get; set; }
            public float value { get; set; }
            public string amount_rounded { get; set; }
            public string currency { get; set; }
        }

        public class All_Inclusive_Amount
        {
            public string amount_unrounded { get; set; }
            public float value { get; set; }
            public string amount_rounded { get; set; }
            public string currency { get; set; }
        }

        public class Charges_Details
        {
            public string translated_copy { get; set; }
            public Amount amount { get; set; }
            public string mode { get; set; }
        }

        public class Amount
        {
            public string currency { get; set; }
            public int value { get; set; }
        }

        public class Price_Display_Config
        {
            public int value { get; set; }
            public string key { get; set; }
        }

        public class Item
        {
            public Item_Amount item_amount { get; set; }
            public string name { get; set; }
            public string inclusion_type { get; set; }
            public Base _base { get; set; }
            public string details { get; set; }
            public string kind { get; set; }
        }

        public class Item_Amount
        {
            public string amount_unrounded { get; set; }
            public float value { get; set; }
            public string amount_rounded { get; set; }
            public string currency { get; set; }
        }

        public class Base
        {
            public float base_amount { get; set; }
            public string kind { get; set; }
            public int percentage { get; set; }
        }

        public class Property_Highlight_Strip
        {
            public Icon_List[] icon_list { get; set; }
            public string name { get; set; }
        }

        public class Icon_List
        {
            public string icon { get; set; }
            public int size { get; set; }
        }

        public class Top_Ufi_Benefits
        {
            public string icon { get; set; }
            public string translated_name { get; set; }
        }

        public class Preference
        {
            public Choice[] choices { get; set; }
            public string id { get; set; }
            public string icon_name { get; set; }
            public string[] room_ids { get; set; }
            public string text { get; set; }
            public int is_disabled { get; set; }
        }

        public class Choice
        {
            public string on_select_text { get; set; }
            public string description { get; set; }
            public int selected { get; set; }
            public int id { get; set; }
            public string text { get; set; }
        }

        public class Block
        {
            public int genius_discount_percentage { get; set; }
            public int max_children_free { get; set; }
            public string is_block_fit { get; set; }
            public int roomtype_id { get; set; }
            public string name { get; set; }
            public float room_surface_in_feet2 { get; set; }
            public Fit_Occupancy fit_occupancy { get; set; }
            public object extrabed_available_amount { get; set; }
            public int dinner_included { get; set; }
            public int is_flash_deal { get; set; }
            public Product_Price_Breakdown product_price_breakdown { get; set; }
            public int breakfast_included { get; set; }
            public int room_count { get; set; }
            public int smoking { get; set; }
            public Detail_Mealplan[] detail_mealplan { get; set; }
            public object[] bh_room_highlights { get; set; }
            public Paymentterms paymentterms { get; set; }
            public object babycots_available_amount { get; set; }
            public int is_domestic_rate { get; set; }
            public int number_of_bathrooms { get; set; }
            public int all_inclusive { get; set; }
            public string max_occupancy { get; set; }
            public string refundable_until { get; set; }
            public int room_surface_in_m2 { get; set; }
            public int can_reserve_free_parking { get; set; }
            public int must_reserve_free_parking { get; set; }
            public int max_children_free_age { get; set; }
            public int pod_ios_migrate_policies_to_smp_fullon { get; set; }
            public int refundable { get; set; }
            public int fit_status { get; set; }
            public Bundle_Extras bundle_extras { get; set; }
            public int extrabed_available { get; set; }
            public int full_board { get; set; }
            public int half_board { get; set; }
            public string name_without_policy { get; set; }
            public int number_of_bedrooms { get; set; }
            public object[] children_ages { get; set; }
            public string mealplan { get; set; }
            public string room_name { get; set; }
            public Block_Text block_text { get; set; }
            public object is_genius_deal { get; set; }
            public int room_id { get; set; }
            public int lunch_included { get; set; }
            public string block_id { get; set; }
            public int is_last_minute_deal { get; set; }
            public int nr_children { get; set; }
            public int package_id { get; set; }
            public int is_smart_deal { get; set; }
            public int fc_deadline_till_midnight { get; set; }
            public int nr_adults { get; set; }
            public object[] b_bsb_campaigns { get; set; }
            public Loyalty_Reward_Data loyalty_reward_data { get; set; }
            public int is_mobile_deal { get; set; }
            public int is_dormitory { get; set; }
            public int deposit_required { get; set; }
            public int babycots_available { get; set; }
        }

        public class Fit_Occupancy
        {
            public int nr_adults { get; set; }
            public object[] children_ages { get; set; }
        }

        public class Product_Price_Breakdown
        {
            public int nr_stays { get; set; }
            public Price_Display_Config1[] price_display_config { get; set; }
            public Net_Amount1 net_amount { get; set; }
            public Excluded_Amount1 excluded_amount { get; set; }
            public Gross_Amount_Hotel_Currency1 gross_amount_hotel_currency { get; set; }
            public int has_long_stays_monthly_rate_price { get; set; }
            public int has_long_stays_weekly_rate_price { get; set; }
            public Item1[] items { get; set; }
            public Gross_Amount1 gross_amount { get; set; }
            public Gross_Amount_Per_Night1 gross_amount_per_night { get; set; }
            public object[] benefits { get; set; }
            public All_Inclusive_Amount_Hotel_Currency1 all_inclusive_amount_hotel_currency { get; set; }
            public Included_Taxes_And_Charges_Amount1 included_taxes_and_charges_amount { get; set; }
            public All_Inclusive_Amount1 all_inclusive_amount { get; set; }
            public Charges_Details1 charges_details { get; set; }
        }

        public class Net_Amount1
        {
            public string amount_unrounded { get; set; }
            public float value { get; set; }
            public string amount_rounded { get; set; }
            public string currency { get; set; }
        }

        public class Excluded_Amount1
        {
            public string amount_unrounded { get; set; }
            public int value { get; set; }
            public string amount_rounded { get; set; }
            public string currency { get; set; }
        }

        public class Gross_Amount_Hotel_Currency1
        {
            public float value { get; set; }
            public string amount_unrounded { get; set; }
            public string currency { get; set; }
            public string amount_rounded { get; set; }
        }

        public class Gross_Amount1
        {
            public float value { get; set; }
            public string amount_unrounded { get; set; }
            public string currency { get; set; }
            public string amount_rounded { get; set; }
        }

        public class Gross_Amount_Per_Night1
        {
            public string currency { get; set; }
            public string amount_rounded { get; set; }
            public float value { get; set; }
            public string amount_unrounded { get; set; }
        }

        public class All_Inclusive_Amount_Hotel_Currency1
        {
            public string amount_rounded { get; set; }
            public string currency { get; set; }
            public string amount_unrounded { get; set; }
            public float value { get; set; }
        }

        public class Included_Taxes_And_Charges_Amount1
        {
            public string amount_unrounded { get; set; }
            public float value { get; set; }
            public string amount_rounded { get; set; }
            public string currency { get; set; }
        }

        public class All_Inclusive_Amount1
        {
            public string currency { get; set; }
            public string amount_rounded { get; set; }
            public float value { get; set; }
            public string amount_unrounded { get; set; }
        }

        public class Charges_Details1
        {
            public string translated_copy { get; set; }
            public Amount1 amount { get; set; }
            public string mode { get; set; }
        }

        public class Amount1
        {
            public int value { get; set; }
            public string currency { get; set; }
        }

        public class Price_Display_Config1
        {
            public int value { get; set; }
            public string key { get; set; }
        }

        public class Item1
        {
            public string details { get; set; }
            public string kind { get; set; }
            public string inclusion_type { get; set; }
            public string name { get; set; }
            public Item_Amount1 item_amount { get; set; }
            public Base1 _base { get; set; }
        }

        public class Item_Amount1
        {
            public float value { get; set; }
            public string amount_unrounded { get; set; }
            public string currency { get; set; }
            public string amount_rounded { get; set; }
        }

        public class Base1
        {
            public float base_amount { get; set; }
            public string kind { get; set; }
            public int percentage { get; set; }
        }

        public class Paymentterms
        {
            public Prepayment prepayment { get; set; }
            public Cancellation cancellation { get; set; }
        }

        public class Prepayment
        {
            public string type_translation { get; set; }
            public string simple_translation { get; set; }
            public string type { get; set; }
            public Info info { get; set; }
            public string extended_type_translation { get; set; }
            public string description { get; set; }
            public Timeline timeline { get; set; }
            public string type_extended { get; set; }
        }

        public class Info
        {
            public object timezone_offset { get; set; }
            public object time_before_midnight { get; set; }
            public object is_midnight { get; set; }
            public object timezone { get; set; }
            public object time { get; set; }
            public string refundable { get; set; }
            public object date { get; set; }
            public int prepayment_at_booktime { get; set; }
            public object date_before { get; set; }
        }

        public class Timeline
        {
            public string currency_code { get; set; }
            public string u_currency_code { get; set; }
            public string policygroup_instance_id { get; set; }
            public int nr_stages { get; set; }
            public Stage[] stages { get; set; }
        }

        public class Stage
        {
            public string limit_from_raw { get; set; }
            public int fee_rounded { get; set; }
            public string limit_from_date { get; set; }
            public string text { get; set; }
            public string amount_pretty { get; set; }
            public int fee_remaining { get; set; }
            public string u_stage_fee_pretty { get; set; }
            public string fee_remaining_pretty { get; set; }
            public int current_stage { get; set; }
            public int is_free { get; set; }
            public int stage_fee { get; set; }
            public string amount { get; set; }
            public string limit_until { get; set; }
            public string stage_fee_pretty { get; set; }
            public string u_fee_remaining_pretty { get; set; }
            public int effective_number { get; set; }
            public int fee { get; set; }
            public string limit_from_time { get; set; }
            public string b_state { get; set; }
            public string u_fee_remaining { get; set; }
            public string u_stage_fee { get; set; }
            public string limit_timezone { get; set; }
            public string limit_until_date { get; set; }
            public string u_fee_pretty { get; set; }
            public int b_number { get; set; }
            public string limit_until_raw { get; set; }
            public string limit_until_time { get; set; }
            public string u_fee { get; set; }
            public string limit_from { get; set; }
            public int is_effective { get; set; }
            public string fee_pretty { get; set; }
            public int after_checkin { get; set; }
        }

        public class Cancellation
        {
            public string type_translation { get; set; }
            public string description { get; set; }
            public Timeline1 timeline { get; set; }
            public string bucket { get; set; }
            public int guaranteed_non_refundable { get; set; }
            public int non_refundable_anymore { get; set; }
            public string type { get; set; }
            public Info1 info { get; set; }
        }

        public class Timeline1
        {
            public Stage1[] stages { get; set; }
            public string currency_code { get; set; }
            public string u_currency_code { get; set; }
            public int nr_stages { get; set; }
            public string policygroup_instance_id { get; set; }
        }

        public class Stage1
        {
            public string u_stage_fee_pretty { get; set; }
            public string fee_remaining_pretty { get; set; }
            public int current_stage { get; set; }
            public string text { get; set; }
            public string text_refundable { get; set; }
            public int fee_remaining { get; set; }
            public string limit_from_date { get; set; }
            public string date_until { get; set; }
            public string limit_from_raw { get; set; }
            public int fee_rounded { get; set; }
            public int effective_number { get; set; }
            public int fee { get; set; }
            public string limit_until { get; set; }
            public string stage_fee_pretty { get; set; }
            public string u_fee_remaining_pretty { get; set; }
            public int is_free { get; set; }
            public int stage_fee { get; set; }
            public int b_number { get; set; }
            public string limit_until_raw { get; set; }
            public string u_fee_pretty { get; set; }
            public string limit_until_date { get; set; }
            public string u_stage_fee { get; set; }
            public string limit_timezone { get; set; }
            public string limit_from_time { get; set; }
            public string b_state { get; set; }
            public string u_fee_remaining { get; set; }
            public string stage_translation { get; set; }
            public string fee_pretty { get; set; }
            public string u_fee { get; set; }
            public string limit_from { get; set; }
            public int is_effective { get; set; }
            public string limit_until_time { get; set; }
            public string amount_pretty { get; set; }
            public float amount { get; set; }
            public string date_from { get; set; }
        }

        public class Info1
        {
            public string date_before { get; set; }
            public string date { get; set; }
            public int refundable { get; set; }
            public int is_midnight { get; set; }
            public string date_raw { get; set; }
            public string time_before_midnight { get; set; }
            public string time { get; set; }
            public string timezone { get; set; }
            public DateTime refundable_date { get; set; }
            public string date_before_raw { get; set; }
            public string timezone_offset { get; set; }
            public DateTime refundable_date_midnight { get; set; }
        }

        public class Bundle_Extras
        {
            public string[] rich_footer { get; set; }
            public Benefit[] benefits { get; set; }
            public string rich_value_add_page_title { get; set; }
            public int bundle_id { get; set; }
            public string highlighted_text { get; set; }
            public string generated_name { get; set; }
            public string icon { get; set; }
            public string has_rich_content { get; set; }
        }

        public class Benefit
        {
            public string name { get; set; }
            public string title { get; set; }
            public string[] details { get; set; }
            public string icon { get; set; }
        }

        public class Block_Text
        {
            public Policy[] policies { get; set; }
        }

        public class Policy
        {
            public string content { get; set; }
            public string _class { get; set; }
            public string mealplan_vector { get; set; }
            public int price { get; set; }
            public string currencycode { get; set; }
        }

        public class Loyalty_Reward_Data
        {
            public object[] reward_detail { get; set; }
        }

        public class Detail_Mealplan
        {
            public int price { get; set; }
            public string currency { get; set; }
            public string title { get; set; }
            public string icon { get; set; }
        }

    }
}
