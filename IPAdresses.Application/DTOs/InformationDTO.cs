using IPAdresses.Application.Utilities;

namespace IPAdresses.API.DTOs
{
    public class InformationDTO
    {
        private string countryName;
        public string CountryName
        {
            get { return StringUtilities.GetReducedString(countryName, 49); }
            set { countryName = value; }
        }

        public string TwoLetterCode { get; set; }
        public string ThreeLetterCode { get; set; }
    
    }
}
