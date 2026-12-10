"""Generated Crop2ML-to-eCrops variable mappings."""

from ecrops.Printable import Printable
from ecrops.Step import Step


class LinkInputsToInsolationFraction(Step):
    """Map inputs required by InsolationFraction."""

    def getparameterslist(self):
        return {}

    def getinputslist(self):
        return {'globalRadiation': {'Description': 'global incident shortwave radiation; STICS trg, protocol SRAD', 'Type': 'Number', 'UnitOfMeasure': 'MJ m-2 d-1', 'StatusVariable': 'status.stics_penman_original.inputs.globalRadiation'}, 'angstromA': {'Description': 'offset of the Angstrom-Prescott relationship; hard-coded in STICS calpenman.f90', 'Type': 'Number', 'UnitOfMeasure': '', 'StatusVariable': "status.allparameters['angstromA']"}, 'angstromB': {'Description': 'slope of the Angstrom-Prescott relationship; hard-coded in STICS calpenman.f90', 'Type': 'Number', 'UnitOfMeasure': '', 'StatusVariable': "status.allparameters['angstromB']"}, 'ExtraterrestrialRadiation.extraterrestrialRadiation': {'Description': 'daily extraterrestrial radiation; STICS rgex', 'Type': 'Number', 'UnitOfMeasure': 'MJ m-2 d-1', 'StatusVariable': 'status.extraterrestrial_radiation.outputs.extraterrestrialRadiation'}}

    def getoutputslist(self):
        return {'InsolationFraction.globalRadiation': {'Description': 'global incident shortwave radiation; STICS trg, protocol SRAD', 'Type': 'Number', 'UnitOfMeasure': 'MJ m-2 d-1', 'StatusVariable': 'status.insolation_fraction.inputs.globalRadiation'}, 'InsolationFraction.angstromA': {'Description': 'offset of the Angstrom-Prescott relationship; hard-coded in STICS calpenman.f90', 'Type': 'Number', 'UnitOfMeasure': '', 'StatusVariable': "status.allparameters['angstromA']"}, 'InsolationFraction.angstromB': {'Description': 'slope of the Angstrom-Prescott relationship; hard-coded in STICS calpenman.f90', 'Type': 'Number', 'UnitOfMeasure': '', 'StatusVariable': "status.allparameters['angstromB']"}, 'InsolationFraction.extraterrestrialRadiation': {'Description': 'daily extraterrestrial radiation; STICS rgex', 'Type': 'Number', 'UnitOfMeasure': 'MJ m-2 d-1', 'StatusVariable': 'status.insolation_fraction.inputs.extraterrestrialRadiation'}}

    def _ensure_namespaces(self, status):
        if not hasattr(status, 'extraterrestrial_radiation'):
            status.extraterrestrial_radiation = Printable()
        model = status.extraterrestrial_radiation
        for section in ('parameters', 'inputs', 'states', 'rates', 'outputs'):
            if not hasattr(model, section):
                setattr(model, section, Printable())
        if not hasattr(status, 'insolation_fraction'):
            status.insolation_fraction = Printable()
        model = status.insolation_fraction
        for section in ('parameters', 'inputs', 'states', 'rates', 'outputs'):
            if not hasattr(model, section):
                setattr(model, section, Printable())
        if not hasattr(status, 'stics_penman_original'):
            status.stics_penman_original = Printable()
        model = status.stics_penman_original
        for section in ('parameters', 'inputs', 'states', 'rates', 'outputs'):
            if not hasattr(model, section):
                setattr(model, section, Printable())
        return status

    def setparameters(self, status):
        self._ensure_namespaces(status)
        status.allparameters['angstromA'] = status.allparameters['angstromA']
        status.allparameters['angstromB'] = status.allparameters['angstromB']
        return status

    def initialize(self, status):
        self._ensure_namespaces(status)
        status.insolation_fraction.inputs.globalRadiation = status.stics_penman_original.inputs.globalRadiation
        status.insolation_fraction.inputs.extraterrestrialRadiation = status.extraterrestrial_radiation.outputs.extraterrestrialRadiation
        return status

    def integrate(self, status):
        return status

    def runstep(self, status):
        self._ensure_namespaces(status)
        status.insolation_fraction.inputs.globalRadiation = status.stics_penman_original.inputs.globalRadiation
        status.insolation_fraction.inputs.extraterrestrialRadiation = status.extraterrestrial_radiation.outputs.extraterrestrialRadiation
        return status
