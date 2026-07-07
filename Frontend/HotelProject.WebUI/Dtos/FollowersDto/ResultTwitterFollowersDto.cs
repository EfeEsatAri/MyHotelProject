namespace HotelProject.WebUI.Dtos.FollowersDto
{
    public class ResultTwitterFollowersDto
    {
        public class Rootobject
        {
            public Data data { get; set; }
        }

        public class Data
        {
            public User user { get; set; }
        }

        public class User
        {
            public Result result { get; set; }
        }

        public class Result
        {
            public string __typename { get; set; }
            public Affiliates_Highlighted_Label affiliates_highlighted_label { get; set; }
            public Avatar avatar { get; set; }
            public Business_Account business_account { get; set; }
            public Core core { get; set; }
            public int creator_subscriptions_count { get; set; }
            public Dm_Permissions dm_permissions { get; set; }
            public bool follow_request_sent { get; set; }
            public bool has_graduated_access { get; set; }
            public string id { get; set; }
            public bool is_blue_verified { get; set; }
            public bool is_profile_translatable { get; set; }
            public Legacy legacy { get; set; }
            public Legacy_Extended_Profile legacy_extended_profile { get; set; }
            public Location location { get; set; }
            public Media_Permissions media_permissions { get; set; }
            public string parody_commentary_fan_label { get; set; }
            public Privacy privacy { get; set; }
            public Profile_Bio profile_bio { get; set; }
            public string profile_description_language { get; set; }
            public string profile_image_shape { get; set; }
            public bool profile_sort_enabled { get; set; }
            public Relationship_Perspectives relationship_perspectives { get; set; }
            public string rest_id { get; set; }
            public bool super_follow_eligible { get; set; }
            public bool super_followed_by { get; set; }
            public bool super_following { get; set; }
            public Verification verification { get; set; }
            public Verification_Info verification_info { get; set; }
        }

        public class Affiliates_Highlighted_Label
        {
        }

        public class Avatar
        {
            public string image_url { get; set; }
        }

        public class Business_Account
        {
        }

        public class Core
        {
            public string created_at { get; set; }
            public string name { get; set; }
            public string screen_name { get; set; }
        }

        public class Dm_Permissions
        {
            public bool can_dm { get; set; }
        }

        public class Legacy
        {
            public bool default_profile { get; set; }
            public bool default_profile_image { get; set; }
            public string description { get; set; }
            public Entities entities { get; set; }
            public int fast_followers_count { get; set; }
            public int favourites_count { get; set; }
            public bool follow_request_sent { get; set; }

            public bool has_custom_timelines { get; set; }
            public bool is_translator { get; set; }
            public int listed_count { get; set; }
            public int media_count { get; set; }
            public bool needs_phone_verification { get; set; }
            public int normal_followers_count { get; set; }
            public bool notifications { get; set; }
            public string[] pinned_tweet_ids_str { get; set; }
            public bool possibly_sensitive { get; set; }
            public string profile_banner_url { get; set; }
            public string profile_interstitial_type { get; set; }
            public int statuses_count { get; set; }
            public string time_zone { get; set; }
            public string translator_type { get; set; }
            public string url { get; set; }
            public int utc_offset { get; set; }
            public bool want_retweets { get; set; }
            public string withheld_description { get; set; }
            public string withheld_scope { get; set; }
        }

        public class Entities
        {
            public Description description { get; set; }
            public Url url { get; set; }
        }

        public class Description
        {
        }

        public class Url
        {
            public Url1[] urls { get; set; }
        }

        public class Url1
        {
            public string display_url { get; set; }
            public string expanded_url { get; set; }
            public int[] indices { get; set; }
            public string url { get; set; }
        }

        public class Legacy_Extended_Profile
        {
        }

        public class Location
        {
            public string location { get; set; }
        }

        public class Media_Permissions
        {
            public bool can_media_tag { get; set; }
        }

        public class Privacy
        {
            public bool _protected { get; set; }
        }

        public class Profile_Bio
        {
            public string description { get; set; }
        }

        public class Relationship_Perspectives
        {
            public bool blocked_by { get; set; }
            public bool blocking { get; set; }
            public bool followed_by { get; set; }
            public bool following { get; set; }
            public bool live_following { get; set; }
            public bool muting { get; set; }
        }

        public class Verification
        {
            public bool verified { get; set; }
        }

        public class Verification_Info
        {
            public Reason reason { get; set; }
        }

        public class Reason
        {
            public Description1 description { get; set; }
        }

        public class Description1
        {
            public Entity[] entities { get; set; }
            public string text { get; set; }
        }

        public class Entity
        {
            public int from_index { get; set; }
            public Ref _ref { get; set; }
            public int to_index { get; set; }
        }

        public class Ref
        {
            public string url { get; set; }
            public string url_type { get; set; }
        }

    }
}
