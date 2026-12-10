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
class Insolationfraction: public DiscreteTimeDyn {
public:
    Insolationfraction(const vd::DynamicsInit& atom, const vd::InitEventList& events) : DiscreteTimeDyn(atom, events)
    {
        // Ces parametres ont une valeur par defaut utilise si la condition n'est pas definie
        angstromA = (events.exist("angstromA")) ? vv::toDouble(events.get("angstromA")) : 0.18;
        angstromB = (events.exist("angstromB")) ? vv::toDouble(events.get("angstromB")) : 0.62;
        //  Variables gérées par ce composant
        insolationFraction.init(this,"insolationFraction", events);
        //  Variables gérées par un autre composant
        extraterrestrialRadiation.init(this,"extraterrestrialRadiation", events);
        globalRadiation.init(this,"globalRadiation", events);
    }
    /**
    * @brief Destructeur de la classe du modèle.
    **/
    virtual ~Insolationfraction() {};
    /**
    * @brief Methode de calcul effectuée à chaque pas de temps
    * @param time la date du pas de temps courant
    */
    virtual void compute(const vd::Time& /*time*/)
    {
        insolationFraction = (globalRadiation() / extraterrestrialRadiation() - angstromA) / angstromB;
        insolationFraction = std::max(insolationFraction(), 0.0);
        insolationFraction = std::min(insolationFraction(), 1.0);
    }
private:
    //Variables d'etat
    /**
    * @brief relative insolation fraction; STICS fracinsol ()
    */
    Var insolationFraction;

    //Entrées
    /**
        * @brief daily extraterrestrial radiation; STICS rgex (MJ m-2 d-1)
        */
    Var extraterrestrialRadiation;/**
        * @brief global incident shortwave radiation; STICS trg, protocol SRAD (MJ m-2 d-1)
        */
    Var globalRadiation;

    //Paramètres du modele
    /**
    * @brief offset of the Angstrom-Prescott relationship; hard-coded in STICS calpenman.f90 ()
    */
    double angstromA;
    /**
    * @brief slope of the Angstrom-Prescott relationship; hard-coded in STICS calpenman.f90 ()
    */
    double angstromB;
};
}
}
DECLARE_DYNAMICS(record::Sticspriestleytaylorstd::Insolationfraction); // balise specifique VLE