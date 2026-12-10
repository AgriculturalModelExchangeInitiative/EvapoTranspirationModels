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
class Netradiation: public DiscreteTimeDyn {
public:
    Netradiation(const vd::DynamicsInit& atom, const vd::InitEventList& events) : DiscreteTimeDyn(atom, events)
    {
        // Ces parametres ont une valeur par defaut utilise si la condition n'est pas definie
        albedo = (events.exist("albedo")) ? vv::toDouble(events.get("albedo")) : 0.2;
        //  Variables gérées par ce composant
        netLongwaveRadiation.init(this,"netLongwaveRadiation", events);
        netRadiation.init(this,"netRadiation", events);
        //  Variables gérées par un autre composant
        insolationFraction.init(this,"insolationFraction", events);
        globalRadiation.init(this,"globalRadiation", events);
        meanTemperature.init(this,"meanTemperature", events);
        vapourPressure.init(this,"vapourPressure", events);
    }
    /**
    * @brief Destructeur de la classe du modèle.
    **/
    virtual ~Netradiation() {};
    /**
    * @brief Methode de calcul effectuée à chaque pas de temps
    * @param time la date du pas de temps courant
    */
    virtual void compute(const vd::Time& /*time*/)
    {
        double STEFAN_BOLTZMANN_DAILY = 4.9e-9;
        double ZERO_CELSIUS_IN_KELVIN = 273.16;
        double CLOUDINESS_OFFSET = 0.1;
        double CLOUDINESS_SLOPE = 0.9;
        double BRUNT_A = 0.56;
        double BRUNT_B = 0.08;
        netLongwaveRadiation = STEFAN_BOLTZMANN_DAILY * (std::pow((meanTemperature() + ZERO_CELSIUS_IN_KELVIN), 4) * (CLOUDINESS_OFFSET + (CLOUDINESS_SLOPE * insolationFraction())) * (BRUNT_A - (BRUNT_B * std::sqrt(vapourPressure()))));
        netRadiation = (1.0 - albedo) * globalRadiation() - netLongwaveRadiation();
    }
private:
    //Variables d'etat
    /**
    * @brief net outgoing longwave radiation; STICS Rglo (MJ m-2 d-1)
    */
    Var netLongwaveRadiation;/**
    * @brief net radiation; STICS rnetpen, protocol NETRAD (MJ m-2 d-1)
    */
    Var netRadiation;

    //Entrées
    /**
        * @brief relative insolation fraction; STICS fracinsol ()
        */
    Var insolationFraction;/**
        * @brief global incident shortwave radiation; STICS trg, protocol SRAD (MJ m-2 d-1)
        */
    Var globalRadiation;/**
        * @brief mean air temperature of the day; STICS tmoy, protocol TAVD (degC)
        */
    Var meanTemperature;/**
        * @brief vapour pressure in air; STICS tpm, protocol VPRSD (there in kPa, multiply by 10) (mbar)
        */
    Var vapourPressure;

    //Paramètres du modele
    /**
    * @brief surface albedo; hard-coded to 0.2 in STICS calpenman.f90, exposed here for the AgMIP ET2 ALBEDO levels 0.12, 0.19 and 0.23 ()
    */
    double albedo;
};
}
}
DECLARE_DYNAMICS(record::Sticspriestleytaylorstd::Netradiation); // balise specifique VLE