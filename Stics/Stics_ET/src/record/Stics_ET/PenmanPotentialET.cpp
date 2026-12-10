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
class Penmanpotentialet: public DiscreteTimeDyn {
public:
    Penmanpotentialet(const vd::DynamicsInit& atom, const vd::InitEventList& events) : DiscreteTimeDyn(atom, events)
    {
        // Ces parametres ont une valeur par defaut utilise si la condition n'est pas definie
        //  Variables gérées par ce composant
        potentialEvapotranspiration.init(this,"potentialEvapotranspiration", events);
        //  Variables gérées par un autre composant
        netRadiation.init(this,"netRadiation", events);
        latentHeat.init(this,"latentHeat", events);
        slopeVapourPressure.init(this,"slopeVapourPressure", events);
        psychrometricConstant.init(this,"psychrometricConstant", events);
        saturationDeficit.init(this,"saturationDeficit", events);
        windSpeed.init(this,"windSpeed", events);
    }
    /**
    * @brief Destructeur de la classe du modèle.
    **/
    virtual ~Penmanpotentialet() {};
    /**
    * @brief Methode de calcul effectuée à chaque pas de temps
    * @param time la date du pas de temps courant
    */
    virtual void compute(const vd::Time& /*time*/)
    {
        potentialEvapotranspiration = penman_from_intermediates(netRadiation(), latentHeat(), slopeVapourPressure(), psychrometricConstant(), saturationDeficit(), windSpeed());
    }
private:
    //Variables d'etat
    /**
    * @brief Penman potential evapotranspiration; STICS etpp (mm d-1)
    */
    Var potentialEvapotranspiration;

    //Entrées
    /**
        * @brief net radiation; STICS rnetpen, protocol NETRAD (MJ m-2 d-1)
        */
    Var netRadiation;/**
        * @brief latent heat of vaporisation; STICS L (MJ kg-1)
        */
    Var latentHeat;/**
        * @brief slope of the saturation vapour pressure curve; STICS deltat (mbar degC-1)
        */
    Var slopeVapourPressure;/**
        * @brief psychrometric constant; STICS gamma (mbar degC-1)
        */
    Var psychrometricConstant;/**
        * @brief saturation vapour pressure deficit; STICS dsat (mbar)
        */
    Var saturationDeficit;/**
        * @brief wind speed at 2 m; STICS tvent2m, protocol WIND (there in km d-1, divide by 86.4). See the package README on which height STICS actually passes here (m s-1)
        */
    Var windSpeed;

    //Paramètres du modele
    double Penmanpotentialet:: penman_from_intermediates(double net_radiation, double latent_heat, double slope, double psychrometric_constant, double saturation_deficit, double wind_speed)
    {
        double res_cyml;
        double WIND_FUNCTION_OFFSET = 0.26;
        double WIND_FUNCTION_SLOPE = 0.54;
        res_cyml = net_radiation / latent_heat * slope / (slope + psychrometric_constant) + (psychrometric_constant / (slope + psychrometric_constant) * (WIND_FUNCTION_OFFSET * (1.0 + (WIND_FUNCTION_SLOPE * wind_speed))) * saturation_deficit);
        res_cyml = std::max(res_cyml, 0.0);
        return res_cyml;
    }
};
}
}
DECLARE_DYNAMICS(record::Sticspriestleytaylorstd::Penmanpotentialet); // balise specifique VLE