pipeline {
 
    agent any
 
    environment {
        IMAGE = "todo-backend-api:${BUILD_NUMBER}"
        NETWORK = "todo-net"
        MYSQL_CONT = "todo-mysql"
        API_CONT = "todo-backend-api"
 
        MYSQL_PWD = "root"
        // Updated to match your database name: tododb
        MYSQL_DB = "tododb"
    }
 
    stages {
 
        stage('Checkout') {
            steps {
                checkout scm
            }
        }
 
        stage('Build Docker Image') {
            steps {
                bat "docker build -t %IMAGE% ."
            }
        }
 
        stage('Create Network') {
            steps {
                bat "docker network create %NETWORK% 2>nul || exit 0"
            }
        }
 
        stage('Start MySQL') {
            steps {
                bat """
                docker rm -f %MYSQL_CONT% 2>nul
 
                docker run -d --name %MYSQL_CONT% --network %NETWORK% ^
                    -e MYSQL_ROOT_PASSWORD=%MYSQL_PWD% ^
                    -e MYSQL_DATABASE=%MYSQL_DB% ^
                    -p 3309:3306 ^
                    -v todo-mysql-data:/var/lib/mysql ^
                    mysql:8.0
                """
            }
        }
 
        stage('Wait for MySQL (HEALTHCHECK equivalent)') {
            steps {
                bat """
                echo Waiting for MySQL to be ready...
 
                :loop
                docker exec %MYSQL_CONT% mysqladmin ping -h localhost -uroot -p%MYSQL_PWD% >nul 2>&1
 
                IF ERRORLEVEL 1 (
                    timeout /t 5 >nul
                    goto loop
                )
 
                echo MySQL is ready!
                """
            }
        }
 
        stage('Run API with Full AppSettings') {
            steps {
                bat """
                docker rm -f %API_CONT% 2>nul
 
                docker run -d --name %API_CONT% --network %NETWORK% ^
                    -e ASPNETCORE_ENVIRONMENT=Development ^
                    -e ASPNETCORE_URLS=http://+:8080 ^
                    -e ConnectionStrings__DefaultConnection="server=%MYSQL_CONT%;port=3306;database=%MYSQL_DB%;user=root;password=%MYSQL_PWD%;AllowPublicKeyRetrieval=True;" ^
                    -e Jwt__Key="SuperSecretKeyForTodoListApplicationPleaseUseLongKey" ^
                    -e Jwt__Issuer="TodoApi" ^
                    -e Jwt__Audience="TodoApi" ^
                    -p 5096:8080 ^
                    %IMAGE%
                """
            }
        }
 
    }

    post {
        success {
            echo "======================================================="
            echo "🎉 Todo List Backend Pipeline Built Successfully!"
            echo "Your .NET API is live at: http://localhost:5096"
            echo "Your MySQL Database local port is: 3309"
            echo "JWT environment overrides injected successfully!"
            echo "======================================================="
        }
        failure {
            echo "❌ Build Failed! Check the logs above to see which Windows step failed."
        }
    }
}