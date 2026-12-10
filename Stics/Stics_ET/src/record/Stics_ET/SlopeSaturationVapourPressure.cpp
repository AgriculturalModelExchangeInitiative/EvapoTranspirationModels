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
class Slopesaturationvapourpressure: public DiscreteTimeDyn {
public:
    Slopesaturationvapourpressure(const vd::DynamicsInit& atom, const vd::InitEventList& events) : DiscreteTimeDyn(atom, events)
    {
        // Ces parametres ont une valeur par defaut utilise si la condition n'est pas definie
        //  Variables gérées par ce composant
        slopeVapourPressure.init(this,"slopeVapourPressure", events);
        //  Variables gérées par un autre composant
        meanTemperature.init(this,"meanTemperature", events);
    }
    /**
    * @brief Destructeur de la classe du modèle.
    **/
    virtual ~Slopesaturationvapourpressure() {};
    /**
    * @brief Methode de calcul effectuée à chaque pas de temps
    * @param time la date du pas de temps courant
    */
    virtual void compute(const vd::Time& /*time*/)
    {
        double SLOPE_HALF_INTERVAL = 0.5;
        slopeVapourPressure = tvar(meanTemperature() + SLOPE_HALF_INTERVAL) - tvar(meanTemperature() - SLOPE_HALF_INTERVAL);
    }
private:
    //Variables d'etat
    /**
    * @brief slope of the saturation vapour pressure curve; STICS delt or deltat (mbar degC-1)
    */
    Var slopeVapourPressure;

    //Entrées
    /**
        * @brief mean air temperature of the day; STICS tmoy, protocol TAVD (degC)
        */
    Var meanTemperature;

    //Paramètres du modele
    double Slopesaturationvapourpressure:: tvar(double temperature)
    {
        double res_cyml;
        double PI = 3.14159265;
        double DEGREES_PER_HALF_TURN = 180.0;
        double TVAR_SCALE = 6.1070;
        double TVAR_EXPONENT = 8.827;
        double TVAR_TEMPERATURE_DIVISOR = 3.0;
        res_cyml = TVAR_SCALE * std::pow((1.0 + (std::sqrt(2.0) * std::sin(temperature / TVAR_TEMPERATURE_DIVISOR * (PI / DEGREES_PER_HALF_TURN)))), TVAR_EXPONENT);
        return res_cyml;
    }
};
}
}
DECLARE_DYNAMICS(record::Sticspriestleytaylorstd::Slopesaturationvapourpressure); // balise specifique VLE