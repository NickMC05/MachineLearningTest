# Unity ML-Agents — Move to Goal

A Unity ML-Agents project that trains an agent to navigate toward a target using reinforcement learning. This README documents the Windows development environment, training workflow, and troubleshooting based on the latest terminal logs from October 25, 2026.

## 1. Development Environment

**Project directory**
```text
C:\Users\Kurni\Documents\GitHub\MachineLearningTest
```

**Verified software versions**

| Component | Version |
|---|---|
| Operating System | Windows |
| Python | 3.10.12 |
| ML-Agents | 1.1.0 |
| ML-Agents Environments | 1.1.0 |
| Unity ML-Agents package | 4.1.0 |
| PyTorch | 2.8.0+cpu |
| NumPy | 1.23.5 |
| ONNX | 1.15.0 |
| Protobuf | 3.20.3 |
| Setuptools | 80.9.0 |
| Communicator API | 1.5.0 |

The Python trainer uses CPU-based PyTorch in this environment.

## 2. Set Up the Python Environment

Activate the Conda environment:

```bat
conda activate mlagents
```

Verify Python and ML-Agents:

```bat
python --version
python -m pip show mlagents
python -m pip show mlagents-envs
```

Verify the key machine-learning dependencies:

```bat
python -c "import torch, numpy, onnx, google.protobuf; print('Torch:', torch.__version__); print('NumPy:', numpy.__version__); print('ONNX:', onnx.__version__); print('Protobuf:', google.protobuf.__version__)"
```

Expected versions from the latest verification:

```text
Torch: 2.8.0+cpu
NumPy: 1.23.5
ONNX: 1.15.0
Protobuf: 3.20.3
```

If you need to restore these verified dependency versions:

```bat
python -m pip install torch==2.8.0
python -m pip install numpy==1.23.5 onnx==1.15.0 protobuf==3.20.3
```

After installing or changing dependencies, run the verification command again.

## 3. Unity Project Setup

1. Open the project in Unity.
2. Confirm that the Unity ML-Agents package is installed.
3. Open the scene containing the `MoveToGoal` agent.
4. Make sure the agent's Behavior Parameters and training environment are configured correctly.
5. Ensure the behavior name matches the behavior reported by the trainer.

The latest terminal logs reported the following behavior:

```text
MoveToGoal?team=0
```

The Unity environment reported package version `4.1.0` and Communicator API version `1.5.0`.

## 4. Train the Agent

From the project root, activate the Conda environment and run:

```bat
conda activate mlagents
mlagents-learn config/moveToGoal.yaml --force
```

The `--force` flag allows the trainer to overwrite the existing results for the same run identifier.

When the trainer displays a message indicating that it is waiting for the Unity environment:

1. Start the configured Unity scene or its built executable.
2. Wait for the Unity environment to connect to the Python trainer.
3. Let the agent interact with the environment while training progresses.

The configuration file used in the latest command is:

```text
config/moveToGoal.yaml
```

Make sure the filename and capitalization match the actual file in your project.

## 5. Latest Training Results — October 25, 2026

The latest training session successfully connected to the Unity environment and began training.

| Training steps | Mean reward |
|---:|---:|
| 10,000 | 0.636 |
| 20,000 | 0.925 |

The mean reward increased between these checkpoints, suggesting that the agent was improving on the task during this run. These two measurements alone do not establish that training had converged.

### ONNX Model Export

The trainer successfully exported the trained model before the session encountered a Unity communication timeout.

Generated model paths:

```text
results\ppo\MoveToGoal\MoveToGoal-24924.onnx
results\ppo\MoveToGoal.onnx
```

The exported ONNX model can be used for inference in Unity, subject to confirming that the model is compatible with the project's inference setup.

### Training Timeout

After the model was exported, the trainer reported:

```text
UnityTimeOutException: The Unity environment took too long to respond
```

The Unity communicator exited before the training session finished normally.

This means that **ONNX export succeeded, but the training session ended with a communication timeout**. The logs do not establish the exact cause of the timeout.

## 6. Using TensorBoard

ML-Agents training statistics can be inspected with TensorBoard:

```bat
tensorboard --logdir results
```

Open the local address printed by TensorBoard in your browser.

Useful metrics to inspect include:

- **Cumulative reward / mean reward:** whether the agent is improving.
- **Episode length:** how many steps the agent takes per episode.
- **Policy and value losses:** training diagnostics, interpreted alongside reward and environment behavior.

Use the available metrics and actual training logs to determine whether the agent has learned a reliable policy.

## 7. Using the Trained Model in Unity

After training, locate the exported model:

```text
results\ppo\MoveToGoal.onnx
```

To test the trained policy:

1. Open the Unity project.
2. Locate the agent's Behavior Parameters component.
3. Assign the exported ONNX model to the model field.
4. Configure the behavior to use inference rather than requiring an active Python trainer.
5. Run the scene and observe whether the agent moves toward the target.

Test the model in the actual environment before assuming that it has learned the desired behavior. Check its performance across multiple episodes and starting positions.

## 8. Troubleshooting

### A. `pkg_resources` Deprecation Warning

The terminal reported a warning that `pkg_resources` is deprecated.

This warning is not necessarily fatal and did not prevent the latest training session from starting. Avoid changing package versions solely to suppress the warning unless a real compatibility problem occurs.

### B. ONNX Export Error: `No module named 'onnxscript'`

An earlier training attempt failed during ONNX export with:

```text
ModuleNotFoundError: No module named 'onnxscript'
```

Installing `onnxscript` led to dependency changes and conflicts, including changes to NumPy, ONNX, and Protobuf.

The environment was subsequently restored to the verified versions listed in Section 1, and PyTorch was changed to `2.8.0`. The latest logs then confirmed successful ONNX export.

**Recommended approach:** preserve the working dependency versions and verify the exported model before installing additional packages. Do not assume that installing the newest version of a dependency will be compatible with the rest of the environment.

### C. Unity Environment Timeout

If you encounter:

```text
UnityTimeOutException: The Unity environment took too long to respond
```

Try the following:

1. Confirm that the Unity environment is still running and responsive.
2. Check the Unity Editor Console for exceptions or repeated errors.
3. Check whether the environment is blocked, paused, or taking too long to process a step.
4. Confirm that the Python trainer and Unity environment use compatible ML-Agents package and Communicator API versions.
5. Restart the environment and trainer, then run a shorter test to determine whether the timeout recurs.

Because the latest run exported its model before the timeout, check whether the model files exist before rerunning training.

### D. Dependency Version Conflicts

If the trainer stops working after installing a package, check the installed versions:

```bat
python -m pip check
python -m pip show torch numpy onnx protobuf mlagents mlagents-envs
```

Compare the results with the verified environment versions in Section 1. Avoid upgrading several interdependent packages at once.

## 9. Useful Commands

```bat
:: Activate the environment
conda activate mlagents

:: Check Python
python --version

:: Check installed ML-Agents packages
python -m pip show mlagents mlagents-envs

:: Check dependency consistency
python -m pip check

:: Verify machine-learning dependencies
python -c "import torch, numpy, onnx, google.protobuf; print(torch.__version__, numpy.__version__, onnx.__version__, google.protobuf.__version__)"

:: Start training
mlagents-learn config/moveToGoal.yaml --force

:: View training metrics
tensorboard --logdir results
```

## 10. Current Status

As of October 25, 2026:

- [x] Python trainer configured in the `mlagents` Conda environment.
- [x] Unity environment connected to the trainer.
- [x] Training reached at least 20,000 steps.
- [x] Mean reward increased from `0.636` at 10,000 steps to `0.925` at 20,000 steps.
- [x] ONNX model export succeeded.
- [ ] Investigate the Unity communication timeout.
- [ ] Verify model inference in Unity.
- [ ] Run additional training and evaluate the policy across multiple episodes.

**Next step:** test `results\ppo\MoveToGoal.onnx` in Unity. If inference works, investigate the timeout separately rather than discarding the exported model or unnecessarily reinstalling the working dependencies.
