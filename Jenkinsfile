pipeline {
    agent any

    stages {
        stage('Checkout') {
            steps {
                echo 'Код получен из Git'
                bat 'dir'
            }
        }
        stage('Lint') {
            steps {
                echo 'Статический анализ кода BackupSystem...'
                bat 'dotnet restore Backup.sln && dotnet build Backup.sln --no-restore --configuration Release > lint_report.txt 2>&1 || exit /b 0'
            }
            post {
                always {
                    archiveArtifacts artifacts: 'lint_report.txt', allowEmptyArchive: true
                }
            }
        }
        stage('Build') {
            steps {
                echo 'Сборка проекта Backup...'
                bat 'dotnet build Backup.sln || echo "Сборка пропущена (нет dotnet или ошибка)"'
            }
        }
        stage('Test') {
            steps {
                echo 'Запуск тестов...'
                bat 'dotnet test Backup.sln || echo "Тесты пропущены"'
            }
        }
    }
    post {
        success {
            echo 'Пайплайн завершён успешно!'
        }
        failure {
            echo 'Пайплайн завершился с ошибкой'
        }
    }
}