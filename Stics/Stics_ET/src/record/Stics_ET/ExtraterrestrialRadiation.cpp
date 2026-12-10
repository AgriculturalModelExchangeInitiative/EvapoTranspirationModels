// @@tagdynamic@@
// @@tagdepends: vle.discrete-time @@endtagdepends

#include <vle/DiscreteTime.hpp>
namespace vd = vle::devs;
namespace vv = vle::value;
// Definition du namespace de la classe du modele
namespace record {
using namespace std;
namespace Sticspriestleytaylorstd {
using namespace vle::discrete_time;
class Extraterrestrialradiation: public DiscreteTimeDyn {
public:
    Extraterrestrialradiation(const vd::DynamicsInit& atom, const vd::InitEventList& events) : DiscreteTimeDyn(atom, events)
    {
        // Ces parametres ont une valeur par defaut utilise si la condition n'est pas definie
        latitude = (events.exist("latitude")) ? vv::toDouble(events.get("latitude")) : 29.652;
        //  Variables gérées par ce composant
        extraterrestrialRadiation.init(this,"extraterrestrialRadiation", events);
        solarDeclination.init(this,"solarDeclination", events);
        //  Variables gérées par un autre composant
        dayOfYear.init(this,"dayOfYear", events);
    }
    /**
    * @brief Destructeur de la classe du modèle.
    **/
    virtual ~Extraterrestrialradiation() {};
    /**
    * @brief Methode de calcul effectuée à chaque pas de temps
    * @param time la date du pas de temps courant
    */
    virtual void compute(const vd::Time& /*time*/)
    {
        double z;
        double x;
        double y;
        double solar;
        double a;
        double u;
        double theta1;
        double theta2;
        double val;
        double day;
        double PI = 3.14159265;
        double DEGREES_PER_HALF_TURN = 180.0;
        double DAYS_PER_YEAR = 365.0;
        double SPRING_REFERENCE_DAY = 80.0;
        double ECCENTRICITY_PHASE = 0.034;
        double OBLIQUITY_SINE = 0.3978;
        double SOLAR_CONSTANT = 1370.0;
        double SECONDS_PER_HOUR = 3600.0;
        double HOURS_PER_DAY = 24.0;
        double ECCENTRICITY_AMPLITUDE = 0.033;
        double JOULE_TO_MEGAJOULE = 1.0e-6;
        double NUMERICAL_TOLERANCE = 1.0e-8;
        day = float(dayOfYear());
        theta1 = 2.0 * PI * (day - SPRING_REFERENCE_DAY) / DAYS_PER_YEAR;
        theta2 = ECCENTRICITY_PHASE * (std::sin(2.0 * PI * day / DAYS_PER_YEAR) - std::sin(2.0 * PI * SPRING_REFERENCE_DAY / DAYS_PER_YEAR));
        solarDeclination = std::asin(OBLIQUITY_SINE * std::sin((theta1 + theta2)));
        z = solarDeclination();
        x = std::sin(z);
        y = std::sin(latitude * (PI / DEGREES_PER_HALF_TURN));
        solar = SOLAR_CONSTANT * SECONDS_PER_HOUR * HOURS_PER_DAY / PI;
        a = -x * y / std::sqrt((1.0 - (x * x)) * (1.0 - (y * y)));
        extraterrestrialRadiation = 0.0;
        if (a < 1.0)
        {
            val = 0.0;
            if (a < 0.0)
            {
                val = PI;
                if (a + 1.0 < 0.0)
                {
                    a = -1.0;
                }
                u = std::sqrt((1.0 - (a * a))) / a;
                val = x * y * (val + std::atan(u) - u);
            }
            if (std::abs(a) < NUMERICAL_TOLERANCE)
            {
                if (std::abs(x) < NUMERICAL_TOLERANCE)
                {
                    val = std::sqrt(1.0 - (y * y));
                }
                else
                {
                    val = std::sqrt(1.0 - (x * x));
                }
            }
            if (a > 0.0)
            {
                u = std::sqrt((1.0 - (a * a))) / a;
                val = x * y * (val + std::atan(u) - u);
            }
            extraterrestrialRadiation = solar * (1.0 + (ECCENTRICITY_AMPLITUDE * std::cos(2.0 * PI / DAYS_PER_YEAR * day))) * val * JOULE_TO_MEGAJOULE;
        }
    }
private:
    //Variables d'etat
    /**
    * @brief daily extraterrestrial radiation; STICS rgex (MJ m-2 d-1)
    */
    Var extraterrestrialRadiation;/**
    * @brief solar declination (rad)
    */
    Var solarDeclination;

    //Entrées
    /**
        * @brief day of year, 1 to 366; STICS reads it from the simulation date (d)
        */
    Var dayOfYear;

    //Paramètres du modele
    /**
    * @brief latitudinal position of the site, negative south; STICS station parameter P_latitude, protocol XLAT (degree)
    */
    double latitude;
};
}
}
DECLARE_DYNAMICS(record::Sticspriestleytaylorstd::Extraterrestrialradiation); // balise specifique VLE